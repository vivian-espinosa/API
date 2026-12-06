using Microsoft.Data.SqlClient;
using Microsoft.OpenApi.Models;
using System.Collections.Concurrent;
using System.Security.Cryptography;
using RefugioApi;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);
// Límites para evitar solicitudes excesivas o indefinidas.
builder.WebHost.ConfigureKestrel(o => { o.Limits.MaxRequestBodySize = 6 * 1024 * 1024; o.Limits.RequestHeadersTimeout = TimeSpan.FromSeconds(10); });
builder.Services.Configure<FormOptions>(o => o.MultipartBodyLengthLimit = 5 * 1024 * 1024 + 65536);
builder.Services.Configure<RouteHandlerOptions>(o => o.ThrowOnBadRequest = true);
builder.Services.ConfigureHttpJsonOptions(o => o.SerializerOptions.NumberHandling = JsonNumberHandling.Strict);
builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = 429;
    o.AddPolicy("login", ctx => RateLimitPartition.GetFixedWindowLimiter(
        ctx.Connection.RemoteIpAddress?.ToString() ?? "local", _ => new FixedWindowRateLimiterOptions
        { PermitLimit = 20, Window = TimeSpan.FromMinutes(1), QueueLimit = 0 }));
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(opciones =>
{
    opciones.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme { Type = SecuritySchemeType.Http, Scheme = "bearer", Description = "Token devuelto por /login" });
    opciones.AddSecurityRequirement(new OpenApiSecurityRequirement { [new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" } }] = Array.Empty<string>() });
});
builder.Services.AddSingleton<Conexion>();
builder.Services.AddSingleton<Imagenes>();
builder.Services.AddCors(opciones => opciones.AddDefaultPolicy(politica => politica
    .WithOrigins(builder.Configuration.GetSection("Cors:Origenes").Get<string[]>() ?? Array.Empty<string>())
    .AllowAnyHeader().AllowAnyMethod()));
var app = builder.Build();
var sesiones = new ConcurrentDictionary<string, SesionApi>();
app.UseRouting();
app.UseCors();
app.Use(async (contexto, siguiente) =>
{
    // Incluso durante la depuración, cancela operaciones que exceden 20 segundos.
    var original = contexto.RequestAborted;
    using var limite = CancellationTokenSource.CreateLinkedTokenSource(original);
    limite.CancelAfter(TimeSpan.FromSeconds(20));
    contexto.RequestAborted = limite.Token;
    contexto.Response.Headers["X-Content-Type-Options"] = "nosniff";
    contexto.Response.Headers["Cache-Control"] = "no-store";
    try { await siguiente(contexto); }
    catch (OperationCanceledException) when (original.IsCancellationRequested) { }
    catch (OperationCanceledException) when (!contexto.Response.HasStarted)
    {
        contexto.RequestAborted = original;
        await Error(contexto, 504, "La operación excedió el tiempo límite. Consulte los datos antes de repetir una modificación.");
    }
    catch (BadHttpRequestException ex) when (!contexto.Response.HasStarted)
    {
        contexto.RequestAborted = original;
        await Error(contexto, ex.StatusCode, ex.StatusCode == 413 ? "El archivo o la solicitud es demasiado grande." : ex.StatusCode == 415 ? "Formato de solicitud no admitido." : "Solicitud inválida: revise el ID, el JSON y los tipos de datos.");
    }
    catch (System.Text.Json.JsonException) when (!contexto.Response.HasStarted)
    {
        contexto.RequestAborted = original;
        await Error(contexto, 400, "JSON inválido o campos obligatorios faltantes.");
    }
    catch (InvalidDataException) when (!contexto.Response.HasStarted)
    {
        contexto.RequestAborted = original;
        await Error(contexto, 400, "Archivo o datos de formulario inválidos.");
    }
    catch (SqlException ex) when (!contexto.Response.HasStarted)
    {
        contexto.RequestAborted = original;
        int codigo = ex.Number is 2601 or 2627 ? 409 : ex.Number is 547 or 8152 or 2628 or 8115 ? 400 : ex.Number is -2 or 1222 ? 504 : ex.Number == 1205 ? 409 : 503;
        app.Logger.LogError(ex, "Error SQL {Numero}", ex.Number);
        string mensaje = ex.Number == 1205 ? "Conflicto temporal de datos. Consulte antes de repetir." : codigo == 409 ? "El código ya existe, incluso si el producto está inactivo." : codigo == 400 ? "Datos inválidos o categoría/proveedor inexistente." : codigo == 504 ? "SQL Server tardó demasiado. Consulte los datos antes de repetir." : "No se pudo acceder a SQL Server. Revise el servicio y la conexión.";
        await Error(contexto, codigo, mensaje);
    }
    catch (Exception ex) when (!contexto.Response.HasStarted)
    {
        contexto.RequestAborted = original;
        app.Logger.LogError(ex, "Error de API");
        await Error(contexto, 500, "Error interno del servidor. Consulte los datos antes de repetir una modificación.");
    }
    finally { contexto.RequestAborted = original; }
});
app.UseStatusCodePages(async estado =>
{
    var ctx = estado.HttpContext;
    int codigo = ctx.Response.StatusCode;
    string mensaje = codigo switch
    {
        400 => "Solicitud inválida.", 401 => "Debe iniciar sesión.", 403 => "No tiene permiso.",
        404 => "Ruta o recurso no encontrado.", 405 => "Método HTTP no permitido.",
        413 => "Solicitud demasiado grande.", 415 => "Formato no admitido.",
        429 => "Demasiadas solicitudes. Intente nuevamente más tarde.", _ => "No se pudo completar la solicitud."
    };
    await Error(ctx, codigo, mensaje);
});
app.UseRateLimiter();
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseSwagger();
app.UseSwaggerUI(o =>
{
    o.InjectJavascript("/swagger-tiempo.js");
    o.UseRequestInterceptor("(request) => { request.signal = AbortSignal.timeout(25000); return request; }");
});

// Inicio de sesión: se comprueba el hash de la base original.
app.MapPost("/login", async (InicioSesion datos, Conexion bd, CancellationToken ct) =>
{
    if (string.IsNullOrWhiteSpace(datos.NombreUsuario) || string.IsNullOrWhiteSpace(datos.Contrasena))
        return Results.BadRequest(new { mensaje = "Usuario y contraseña son obligatorios." });
    if (datos.NombreUsuario.Length > 50 || datos.Contrasena.Length > 256) return Results.BadRequest(new { mensaje = "Usuario o contraseña demasiado largos." });
    await using var con = bd.CrearConexion(); await con.OpenAsync(ct);
    using var cmd = Comando("SELECT IdUsuario, NombreCompleto, Rol, ContrasenaHash, Sal, Iteraciones FROM Usuarios WHERE NombreUsuario=@usuario AND Activo=1", con);
    cmd.Parameters.AddWithValue("@usuario", datos.NombreUsuario.Trim());
    UsuarioSesion? usuario = null;
    await using (var lector = await cmd.ExecuteReaderAsync(ct))
    {
        if (await lector.ReadAsync(ct) && Seguridad.ComprobarContrasena(datos.Contrasena, (byte[])lector["Sal"], (int)lector["Iteraciones"], (byte[])lector["ContrasenaHash"]))
            usuario = new UsuarioSesion((int)lector["IdUsuario"], (string)lector["NombreCompleto"], (string)lector["Rol"]);
    }
    if (usuario is null) return Results.Json(new { mensaje = "Credenciales inválidas o usuario inactivo." }, statusCode: 401);
    foreach (var entrada in sesiones) if (entrada.Value.Vence <= DateTimeOffset.UtcNow) sesiones.TryRemove(entrada.Key, out _);
    string token = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
    await Registrar(con, null, usuario.IdUsuario, "Login", "Iniciar sesión", "Inicio de sesión desde API.", ct);
    if (sesiones.Count >= 1000) return Results.Json(new { mensaje = "Demasiadas sesiones activas." }, statusCode: 429);
    sesiones[token] = new SesionApi(usuario.IdUsuario, DateTimeOffset.UtcNow.AddHours(2));
    return Results.Ok(new { token, usuario });
}).RequireRateLimiting("login").Produces(200).Produces(400).Produces(401).Produces(429).Produces(503).Produces(504);

// Se verifica la sesión en el servidor antes de ejecutar cada endpoint protegido.
app.Use(async (contexto, siguiente) =>
{
    if (new[] { "/productos", "/categorias", "/proveedores", "/sesion", "/logout" }.Any(p => contexto.Request.Path.StartsWithSegments(p, StringComparison.OrdinalIgnoreCase)))
    {
        var ct = contexto.RequestAborted;
        string token = ObtenerToken(contexto);
        if (token.Length != 64 || !sesiones.TryGetValue(token, out var sesion) || sesion.Vence <= DateTimeOffset.UtcNow)
        {
            sesiones.TryRemove(token, out _);
            await Results.Json(new { mensaje = "Debe iniciar sesión." }, statusCode: 401).ExecuteAsync(contexto); return;
        }
        await using var con = contexto.RequestServices.GetRequiredService<Conexion>().CrearConexion(); await con.OpenAsync(ct);
        using var cmd = Comando("SELECT NombreCompleto, Rol FROM Usuarios WHERE IdUsuario=@id AND Activo=1", con);
        cmd.Parameters.AddWithValue("@id", sesion.IdUsuario);
        await using var lector = await cmd.ExecuteReaderAsync(ct);
        if (!await lector.ReadAsync(ct)) { sesiones.TryRemove(token, out _); await Results.Json(new { mensaje = "Usuario inactivo." }, statusCode: 401).ExecuteAsync(contexto); return; }
        string rol = lector.GetString(1);
        if (rol is not ("Administrador" or "Vendedor")) { await Error(contexto, 403, "Rol no autorizado."); return; }
        contexto.Items["Usuario"] = new UsuarioSesion(sesion.IdUsuario, lector.GetString(0), rol);
    }
    await siguiente(contexto);
});
app.MapGet("/sesion", (HttpContext ctx) => Results.Ok(Usuario(ctx))).Produces(200).Produces(401).Produces(403).Produces(503).Produces(504);
app.MapPost("/logout", async (HttpContext ctx, Conexion bd, CancellationToken ct) =>
{
    sesiones.TryRemove(ObtenerToken(ctx), out _);
    await using var con = bd.CrearConexion(); await con.OpenAsync(ct);
    await Registrar(con, null, Usuario(ctx).IdUsuario, "Login", "Cerrar sesión", "Cierre de sesión desde API.", ct);
    return Results.NoContent();
}).Produces(204).Produces(401).Produces(503).Produces(504);

// GET: listar y obtener por ID.
app.MapGet("/productos", async (string? buscar, Conexion bd, CancellationToken ct) =>
{
    if (buscar?.Length > 100) return Results.BadRequest(new { mensaje = "Búsqueda demasiado larga (máximo 100 caracteres)." });
    return Results.Ok(await LeerProductos(bd, null, buscar, ct));
}).Produces(200).Produces(400).Produces(401).Produces(503).Produces(504);
app.MapGet("/productos/{id}", async (int id, Conexion bd, CancellationToken ct) =>
{
    if (id <= 0) return Results.BadRequest(new { mensaje = "El ID debe ser un entero positivo." });
    var p = (await LeerProductos(bd, id, null, ct)).FirstOrDefault();
    return p is null ? Results.NotFound(new { mensaje = "Producto no encontrado." }) : Results.Ok(p);
}).Produces(200).Produces(400).Produces(401).Produces(404).Produces(503).Produces(504);
// POST: registrar un producto.
app.MapPost("/productos", async (Producto nuevo, Conexion bd, HttpContext ctx, Imagenes imagenes, CancellationToken ct) =>
{
    if (nuevo.IdProducto != 0 || !nuevo.Activo) return Results.BadRequest(new { mensaje = "El ID es automático y un producto nuevo debe estar activo." });
    string? error = Validar(nuevo, imagenes);
    if (error != null) return Results.BadRequest(new { mensaje = error });
    await using var con = bd.CrearConexion(); await con.OpenAsync(ct); await using var transaccion = (SqlTransaction)await con.BeginTransactionAsync(ct);
    using var cmd = Comando("INSERT INTO Productos (Codigo,Nombre,Descripcion,TipoProducto,PrecioVenta,Stock,IdCategoria,IdProveedor,EsSujetoImpuesto,TasaImpuesto,RutaImagen) OUTPUT INSERTED.IdProducto VALUES (@codigo,@nombre,@descripcion,@tipo,@precio,@stock,@categoria,@proveedor,@impuesto,@tasa,@ruta)", con, transaccion);
    Parametros(cmd, nuevo); nuevo.IdProducto = (int)(await cmd.ExecuteScalarAsync(ct))!; nuevo.Activo = true;
    await Registrar(con, transaccion, Usuario(ctx).IdUsuario, "Productos", "Insertar", "Producto creado. ID: " + nuevo.IdProducto, ct);
    await transaccion.CommitAsync(ct); return Results.Created($"/productos/{nuevo.IdProducto}", nuevo);
}).Produces(201).Produces(400).Produces(401).Produces(409).Produces(503).Produces(504);
// PUT: actualizar los datos del producto existente.
app.MapPut("/productos/{id}", async (int id, Producto datos, Conexion bd, HttpContext ctx, Imagenes imagenes, CancellationToken ct) =>
{
    if (id <= 0 || (datos.IdProducto != 0 && datos.IdProducto != id)) return Results.BadRequest(new { mensaje = "ID inválido o distinto al del producto enviado." });
    if (!datos.Activo) return Results.BadRequest(new { mensaje = "Use DELETE para desactivar un producto." });
    string? error = Validar(datos, imagenes); if (error != null) return Results.BadRequest(new { mensaje = error });
    await using var con = bd.CrearConexion(); await con.OpenAsync(ct); await using var transaccion = (SqlTransaction)await con.BeginTransactionAsync(ct);
    using var cmd = Comando("UPDATE Productos SET Codigo=@codigo,Nombre=@nombre,Descripcion=@descripcion,TipoProducto=@tipo,PrecioVenta=@precio,Stock=@stock,IdCategoria=@categoria,IdProveedor=@proveedor,EsSujetoImpuesto=@impuesto,TasaImpuesto=@tasa,RutaImagen=COALESCE(@ruta,RutaImagen) WHERE IdProducto=@id AND Activo=1", con, transaccion);
    Parametros(cmd, datos); cmd.Parameters.AddWithValue("@id", id);
    if (await cmd.ExecuteNonQueryAsync(ct) == 0) return Results.NotFound(new { mensaje = "Producto no encontrado." });
    await Registrar(con, transaccion, Usuario(ctx).IdUsuario, "Productos", "Actualizar", "Producto actualizado. ID: " + id, ct);
    await transaccion.CommitAsync(ct); return Results.NoContent();
}).Produces(204).Produces(400).Produces(401).Produces(404).Produces(409).Produces(503).Produces(504);
// DELETE: borrado lógico, igual que en WinForms.
app.MapDelete("/productos/{id}", async (int id, Conexion bd, HttpContext ctx, CancellationToken ct) =>
{
    if (id <= 0) return Results.BadRequest(new { mensaje = "El ID debe ser un entero positivo." });
    await using var con = bd.CrearConexion(); await con.OpenAsync(ct); await using var transaccion = (SqlTransaction)await con.BeginTransactionAsync(ct);
    using var cmd = Comando("UPDATE Productos SET Activo=0 WHERE IdProducto=@id AND Activo=1", con, transaccion);
    cmd.Parameters.AddWithValue("@id", id);
    if (await cmd.ExecuteNonQueryAsync(ct) == 0) return Results.NotFound(new { mensaje = "Producto no encontrado." });
    await Registrar(con, transaccion, Usuario(ctx).IdUsuario, "Productos", "Desactivar", "Producto desactivado. ID: " + id, ct);
    await transaccion.CommitAsync(ct); return Results.NoContent();
}).Produces(204).Produces(400).Produces(401).Produces(404).Produces(409).Produces(503).Produces(504);
// Consultas auxiliares para los ComboBox del formulario web.
app.MapGet("/categorias", async (Conexion bd, CancellationToken ct) => Results.Ok(await LeerOpciones(bd, "SELECT IdCategoria, Nombre FROM Categorias ORDER BY Nombre", ct))).Produces(200).Produces(401).Produces(503).Produces(504);
app.MapGet("/proveedores", async (Conexion bd, CancellationToken ct) => Results.Ok(await LeerOpciones(bd, "SELECT IdProveedor, Nombre FROM Proveedores ORDER BY Nombre", ct))).Produces(200).Produces(401).Produces(503).Produces(504);
// JPG y PNG: se valida y decodifica el archivo antes de enlazarlo al producto.
app.MapPost("/productos/{id}/imagen", async (int id, IFormFile archivo, Conexion bd, Imagenes imagenes, HttpContext ctx, CancellationToken ct) =>
{
    if (id <= 0) return Results.BadRequest(new { mensaje = "ID inválido." });
    if ((await LeerProductos(bd, id, null, ct)).Count == 0) return Results.NotFound(new { mensaje = "Producto no encontrado." });
    var (ruta, error) = await imagenes.Guardar(archivo, ct);
    if (ruta == null) return Results.BadRequest(new { mensaje = error });
    // Si falla SQL, la imagen anterior se conserva. No se borra un archivo si el resultado del commit es incierto.
    bool commitIniciado = false;
    try
    {
        await using var con = bd.CrearConexion(); await con.OpenAsync(ct);
        await using var tx = (SqlTransaction)await con.BeginTransactionAsync(ct);
        using var cmd = Comando("UPDATE Productos SET RutaImagen=@ruta WHERE IdProducto=@id AND Activo=1", con, tx);
        cmd.Parameters.AddWithValue("@ruta", ruta); cmd.Parameters.AddWithValue("@id", id);
        if (await cmd.ExecuteNonQueryAsync(ct) == 0) { imagenes.Eliminar(ruta); return Results.NotFound(new { mensaje = "Producto no encontrado." }); }
        await Registrar(con, tx, Usuario(ctx).IdUsuario, "Productos", "Actualizar", "Imagen actualizada. ID: " + id, ct);
        commitIniciado = true;
        await tx.CommitAsync(ct);
        return Results.Ok(new { rutaImagen = ruta });
    }
    catch
    {
        if (!commitIniciado)
        {
            try { imagenes.Eliminar(ruta); } catch (Exception ex) { app.Logger.LogWarning(ex, "No se pudo limpiar una imagen sin asociar."); }
        }
        throw;
    }
}).DisableAntiforgery().Produces(200).Produces(400).Produces(401).Produces(404).Produces(413).Produces(503).Produces(504);

app.MapGet("/productos/{id}/imagen", async (int id, bool? descargar, Conexion bd, Imagenes imagenes, CancellationToken ct) =>
{
    if (id <= 0) return Results.BadRequest(new { mensaje = "ID inválido." });
    var producto = (await LeerProductos(bd, id, null, ct)).FirstOrDefault();
    string? archivo = imagenes.Archivo(producto?.RutaImagen);
    if (archivo == null || !File.Exists(archivo)) return Results.NotFound(new { mensaje = "El producto no tiene una imagen JPG o PNG disponible." });
    string tipo = Path.GetExtension(archivo).Equals(".png", StringComparison.OrdinalIgnoreCase) ? "image/png" : "image/jpeg";
    return Results.File(archivo, tipo, descargar == true ? Path.GetFileName(archivo) : null);
}).Produces(200).Produces(400).Produces(401).Produces(404).Produces(503).Produces(504);
app.Run();

static SqlCommand Comando(string sql, SqlConnection con, SqlTransaction? tx = null) => new SqlCommand(sql, con, tx) { CommandTimeout = 7 };
static Task Error(HttpContext ctx, int codigo, string mensaje) => Results.Json(new { mensaje }, statusCode: codigo).ExecuteAsync(ctx);
static string ObtenerToken(HttpContext ctx) { string cabecera = ctx.Request.Headers.Authorization.ToString(); return cabecera.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase) ? cabecera[7..].Trim() : ""; }
static UsuarioSesion Usuario(HttpContext ctx) => (UsuarioSesion)ctx.Items["Usuario"]!;
static async Task Registrar(SqlConnection con, SqlTransaction? tx, int id, string modulo, string accion, string descripcion, CancellationToken ct)
{
    using var cmd = Comando("INSERT INTO Bitacora (IdUsuario,Modulo,Accion,Descripcion) VALUES (@id,@modulo,@accion,@descripcion)", con, tx);
    cmd.Parameters.AddWithValue("@id", id); cmd.Parameters.AddWithValue("@modulo", modulo); cmd.Parameters.AddWithValue("@accion", accion); cmd.Parameters.AddWithValue("@descripcion", descripcion); await cmd.ExecuteNonQueryAsync(ct);
}
static async Task<List<Producto>> LeerProductos(Conexion bd, int? id, string? buscar, CancellationToken ct)
{
    var lista = new List<Producto>(); await using var con = bd.CrearConexion(); await con.OpenAsync(ct);
    using var cmd = Comando("SELECT * FROM Productos WHERE Activo=1 AND (@id IS NULL OR IdProducto=@id) AND (Nombre LIKE @buscar OR Codigo LIKE @buscar) ORDER BY Nombre", con);
    cmd.Parameters.Add("@id", System.Data.SqlDbType.Int).Value = (object?)id ?? DBNull.Value;
    cmd.Parameters.AddWithValue("@buscar", "%" + (buscar ?? "").Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]") + "%");
    await using var r = await cmd.ExecuteReaderAsync(ct);
    while (await r.ReadAsync(ct)) lista.Add(new Producto { IdProducto=(int)r["IdProducto"], Codigo=(string)r["Codigo"], Nombre=(string)r["Nombre"], Descripcion=r["Descripcion"] as string, TipoProducto=(string)r["TipoProducto"], PrecioVenta=(decimal)r["PrecioVenta"], Stock=(int)r["Stock"], IdCategoria=(int)r["IdCategoria"], IdProveedor=(int)r["IdProveedor"], EsSujetoImpuesto=(bool)r["EsSujetoImpuesto"], TasaImpuesto=(decimal)r["TasaImpuesto"], Activo=(bool)r["Activo"], RutaImagen=r["RutaImagen"] as string });
    return lista;
}
static async Task<List<object>> LeerOpciones(Conexion bd, string consulta, CancellationToken ct)
{
    var lista = new List<object>(); await using var con = bd.CrearConexion(); await con.OpenAsync(ct); using var cmd = Comando(consulta, con); await using var r = await cmd.ExecuteReaderAsync(ct);
    while (await r.ReadAsync(ct)) lista.Add(new { id=r.GetInt32(0), nombre=r.GetString(1) }); return lista;
}
static string? Validar(Producto p, Imagenes imagenes)
{
    if (string.IsNullOrWhiteSpace(p.Codigo) || p.Codigo.Length>20 || string.IsNullOrWhiteSpace(p.Nombre) || p.Nombre.Length>100) return "Código y nombre obligatorios (máximo 20 y 100 caracteres).";
    if (p.TipoProducto is not ("Libro" or "Papeleria")) return "Seleccione Libro o Papelería.";
    if (p.PrecioVenta <= 0 || p.PrecioVenta > 99999999.99m || p.Stock < 0 || p.IdCategoria <= 0 || p.IdProveedor <= 0) return "Revise precio, stock, categoría y proveedor.";
    if (p.TasaImpuesto < 0 || p.TasaImpuesto > 100 || (p.EsSujetoImpuesto ? p.TasaImpuesto <= 0 : p.TasaImpuesto != 0)) return "Revise la tasa de ITBMS.";
    if (p.PrecioVenta != decimal.Round(p.PrecioVenta, 2) || p.TasaImpuesto != decimal.Round(p.TasaImpuesto, 2)) return "El precio y la tasa admiten hasta dos decimales.";
    if (p.Codigo.Any(char.IsControl) || p.Nombre.Any(char.IsControl)) return "Código o nombre contienen caracteres de control.";
    if (p.Descripcion?.Length > 300 || p.RutaImagen?.Length > 500) return "Descripción o ruta demasiado larga.";
    if (p.RutaImagen != null && !imagenes.RutaValida(p.RutaImagen)) return "Ruta de imagen no válida. Utilice la carga de imágenes JPG o PNG.";
    return null;
}
static void Parametros(SqlCommand cmd, Producto p)
{
    cmd.Parameters.AddWithValue("@codigo", p.Codigo.Trim()); cmd.Parameters.AddWithValue("@nombre", p.Nombre.Trim()); cmd.Parameters.AddWithValue("@descripcion", (object?)p.Descripcion ?? DBNull.Value); cmd.Parameters.AddWithValue("@tipo", p.TipoProducto);
    var precio = cmd.Parameters.Add("@precio", System.Data.SqlDbType.Decimal); precio.Precision=10; precio.Scale=2; precio.Value=p.PrecioVenta;
    cmd.Parameters.AddWithValue("@stock", p.Stock); cmd.Parameters.AddWithValue("@categoria", p.IdCategoria); cmd.Parameters.AddWithValue("@proveedor", p.IdProveedor); cmd.Parameters.AddWithValue("@impuesto", p.EsSujetoImpuesto);
    var tasa=cmd.Parameters.Add("@tasa", System.Data.SqlDbType.Decimal); tasa.Precision=5; tasa.Scale=2; tasa.Value=p.TasaImpuesto;
    cmd.Parameters.AddWithValue("@ruta", string.IsNullOrWhiteSpace(p.RutaImagen) ? DBNull.Value : (object)p.RutaImagen);
}
