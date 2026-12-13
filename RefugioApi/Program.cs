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
        string mensaje = ex.Number == 1205 ? "Conflicto temporal de datos. Consulte antes de repetir." : codigo == 409 ? "Ya existe un registro con ese valor único, incluso si está inactivo." : codigo == 400 ? "Datos inválidos, referencia inexistente o registro relacionado con otros datos." : codigo == 504 ? "SQL Server tardó demasiado. Consulte los datos antes de repetir." : "No se pudo acceder a SQL Server. Revise el servicio y la conexión.";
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
    o.InjectJavascript("/js/swagger-tiempo.js");
    o.UseRequestInterceptor("(request) => { request.signal = AbortSignal.timeout(25000); return request; }");
});

// Inicio de sesión: se comprueba el hash de la base original.
app.MapPost("/login", async (InicioSesion datos, Conexion bd, HttpContext ctx, CancellationToken ct) =>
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
    if (usuario is null)
    {
        await Registrar(con, null, null, "Login", "Login fallido", "Credenciales inválidas o usuario inactivo. " + Origen(ctx), ct);
        return Results.Json(new { mensaje = "Credenciales inválidas o usuario inactivo." }, statusCode: 401);
    }
    foreach (var entrada in sesiones) if (entrada.Value.Vence <= DateTimeOffset.UtcNow) sesiones.TryRemove(entrada.Key, out _);
    string token = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
    await Registrar(con, null, usuario.IdUsuario, "Login", "Iniciar sesión", "Inicio de sesión. " + Origen(ctx), ct);
    if (sesiones.Count >= 1000) return Results.Json(new { mensaje = "Demasiadas sesiones activas." }, statusCode: 429);
    sesiones[token] = new SesionApi(usuario.IdUsuario, DateTimeOffset.UtcNow.AddHours(2));
    return Results.Ok(new { token, usuario });
}).RequireRateLimiting("login").Produces(200).Produces(400).Produces(401).Produces(429).Produces(503).Produces(504);

// Se verifica la sesión en el servidor antes de ejecutar cada endpoint protegido.
app.Use(async (contexto, siguiente) =>
{
    if (new[] { "/productos", "/categorias", "/proveedores", "/clientes", "/ventas", "/usuarios", "/bitacora", "/sesion", "/logout" }.Any(p => contexto.Request.Path.StartsWithSegments(p, StringComparison.OrdinalIgnoreCase)))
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
        if (rol != "Administrador" && (contexto.Request.Path.StartsWithSegments("/usuarios", StringComparison.OrdinalIgnoreCase) || contexto.Request.Path.StartsWithSegments("/bitacora", StringComparison.OrdinalIgnoreCase)))
        { await Error(contexto, 403, "Solo el administrador tiene acceso a este módulo."); return; }
        contexto.Items["Usuario"] = new UsuarioSesion(sesion.IdUsuario, lector.GetString(0), rol);
    }
    await siguiente(contexto);
});
app.MapGet("/sesion", (HttpContext ctx) => Results.Ok(Usuario(ctx))).Produces(200).Produces(401).Produces(403).Produces(503).Produces(504);
app.MapPost("/logout", async (HttpContext ctx, Conexion bd, CancellationToken ct) =>
{
    sesiones.TryRemove(ObtenerToken(ctx), out _);
    await using var con = bd.CrearConexion(); await con.OpenAsync(ct);
    await Registrar(con, null, Usuario(ctx).IdUsuario, "Login", "Cerrar sesión", "Cierre de sesión. " + Origen(ctx), ct);
    return Results.NoContent();
}).Produces(204).Produces(401).Produces(503).Produces(504);

// GET: listar y obtener por ID.
app.MapGet("/productos", async (string? buscar, Conexion bd, CancellationToken ct) =>
{
    if (buscar?.Length > 100) return Results.BadRequest(new { mensaje = "Búsqueda demasiado larga (máximo 100 caracteres)." });
    return Results.Ok(await LeerProductos(bd, null, buscar, ct));
}).WithTags("Productos").Produces(200).Produces(400).Produces(401).Produces(503).Produces(504);
app.MapGet("/productos/{id}", async (int id, Conexion bd, CancellationToken ct) =>
{
    if (id <= 0) return Results.BadRequest(new { mensaje = "El ID debe ser un entero positivo." });
    var p = (await LeerProductos(bd, id, null, ct)).FirstOrDefault();
    return p is null ? Results.NotFound(new { mensaje = "Producto no encontrado." }) : Results.Ok(p);
}).WithTags("Productos").Produces(200).Produces(400).Produces(401).Produces(404).Produces(503).Produces(504);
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
}).WithTags("Productos").Produces(201).Produces(400).Produces(401).Produces(409).Produces(503).Produces(504);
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
}).WithTags("Productos").Produces(204).Produces(400).Produces(401).Produces(404).Produces(409).Produces(503).Produces(504);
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
}).WithTags("Productos").Produces(204).Produces(400).Produces(401).Produces(404).Produces(409).Produces(503).Produces(504);
// Módulos del proyecto original: rutas Minimal API y consultas parametrizadas.
app.MapGet("/categorias", async (Conexion bd, CancellationToken ct) => Results.Ok(await LeerFilas(bd, "SELECT IdCategoria, IdCategoria AS Id, Nombre, Descripcion FROM Categorias ORDER BY Nombre", null, ct)));
app.MapGet("/categorias/{id}", async (int id, Conexion bd, CancellationToken ct) => await LeerUno(bd, "SELECT IdCategoria, IdCategoria AS Id, Nombre, Descripcion FROM Categorias WHERE IdCategoria=@id", id, ct));
app.MapPost("/categorias", async (Categoria datos, Conexion bd, HttpContext ctx, CancellationToken ct) =>
{
    if (datos.IdCategoria != 0) return Results.BadRequest(new { mensaje = "ID inválido o no coincide con la ruta." });
    if (!TextoValido(datos.Nombre, 50, true) || !TextoValido(datos.Descripcion, 200)) return Results.BadRequest(new { mensaje = "Revise los campos obligatorios, formato y longitud de los datos." });
    await using var con = bd.CrearConexion(); await con.OpenAsync(ct);
    await using var tx = (SqlTransaction)await con.BeginTransactionAsync(ct);
    using var cmd = Comando("INSERT INTO Categorias (Nombre, Descripcion) OUTPUT INSERTED.IdCategoria VALUES (@Nombre, @Descripcion)", con, tx);
    cmd.Parameters.AddWithValue("@Nombre", (object?)datos.Nombre?.Trim() ?? DBNull.Value);
    cmd.Parameters.AddWithValue("@Descripcion", (object?)datos.Descripcion?.Trim() ?? DBNull.Value);
    int nuevoId = Convert.ToInt32(await cmd.ExecuteScalarAsync(ct));
    await Registrar(con, tx, Usuario(ctx).IdUsuario, "Categorias", "Registrar", "ID: " + nuevoId, ct);
    await tx.CommitAsync(ct);
    return Results.Created($"/categorias/{nuevoId}", new { idCategoria = nuevoId });
});
app.MapPut("/categorias/{id}", async (int id, Categoria datos, Conexion bd, HttpContext ctx, CancellationToken ct) =>
{
    if (id <= 0 || (datos.IdCategoria != 0 && datos.IdCategoria != id)) return Results.BadRequest(new { mensaje = "ID inválido o no coincide con la ruta." });
    if (!TextoValido(datos.Nombre, 50, true) || !TextoValido(datos.Descripcion, 200)) return Results.BadRequest(new { mensaje = "Revise los campos obligatorios, formato y longitud de los datos." });
    await using var con = bd.CrearConexion(); await con.OpenAsync(ct);
    await using var tx = (SqlTransaction)await con.BeginTransactionAsync(ct);
    using var cmd = Comando("UPDATE Categorias SET Nombre=@Nombre, Descripcion=@Descripcion WHERE IdCategoria=@id", con, tx);
    cmd.Parameters.AddWithValue("@Nombre", (object?)datos.Nombre?.Trim() ?? DBNull.Value);
    cmd.Parameters.AddWithValue("@Descripcion", (object?)datos.Descripcion?.Trim() ?? DBNull.Value);
    cmd.Parameters.AddWithValue("@id", id);
    if (await cmd.ExecuteNonQueryAsync(ct) == 0) return Results.NotFound(new { mensaje = "Registro no encontrado." });
    await Registrar(con, tx, Usuario(ctx).IdUsuario, "Categorias", "Actualizar", "ID: " + id, ct);
    await tx.CommitAsync(ct); return Results.NoContent();
});
app.MapDelete("/categorias/{id}", async (int id, Conexion bd, HttpContext ctx, CancellationToken ct) =>
    await EliminarRegistro(bd, ctx, id, "DELETE FROM Categorias WHERE IdCategoria=@id", "Categorias", "Eliminar", ct));
app.MapGet("/proveedores", async (Conexion bd, CancellationToken ct) => Results.Ok(await LeerFilas(bd, "SELECT IdProveedor, IdProveedor AS Id, Nombre, Telefono, Correo, Direccion FROM Proveedores ORDER BY Nombre", null, ct)));
app.MapGet("/proveedores/{id}", async (int id, Conexion bd, CancellationToken ct) => await LeerUno(bd, "SELECT IdProveedor, IdProveedor AS Id, Nombre, Telefono, Correo, Direccion FROM Proveedores WHERE IdProveedor=@id", id, ct));
app.MapPost("/proveedores", async (Proveedor datos, Conexion bd, HttpContext ctx, CancellationToken ct) =>
{
    if (datos.IdProveedor != 0) return Results.BadRequest(new { mensaje = "ID inválido o no coincide con la ruta." });
    if (!TextoValido(datos.Nombre, 100, true) || !TextoValido(datos.Telefono, 20) || !TextoValido(datos.Correo, 100) || !TextoValido(datos.Direccion, 150) || !CorreoValido(datos.Correo)) return Results.BadRequest(new { mensaje = "Revise los campos obligatorios, formato y longitud de los datos." });
    await using var con = bd.CrearConexion(); await con.OpenAsync(ct);
    await using var tx = (SqlTransaction)await con.BeginTransactionAsync(ct);
    using var cmd = Comando("INSERT INTO Proveedores (Nombre, Telefono, Correo, Direccion) OUTPUT INSERTED.IdProveedor VALUES (@Nombre, @Telefono, @Correo, @Direccion)", con, tx);
    cmd.Parameters.AddWithValue("@Nombre", (object?)datos.Nombre?.Trim() ?? DBNull.Value);
    cmd.Parameters.AddWithValue("@Telefono", (object?)datos.Telefono?.Trim() ?? DBNull.Value);
    cmd.Parameters.AddWithValue("@Correo", (object?)datos.Correo?.Trim() ?? DBNull.Value);
    cmd.Parameters.AddWithValue("@Direccion", (object?)datos.Direccion?.Trim() ?? DBNull.Value);
    int nuevoId = Convert.ToInt32(await cmd.ExecuteScalarAsync(ct));
    await Registrar(con, tx, Usuario(ctx).IdUsuario, "Proveedores", "Registrar", "ID: " + nuevoId, ct);
    await tx.CommitAsync(ct);
    return Results.Created($"/proveedores/{nuevoId}", new { idProveedor = nuevoId });
});
app.MapPut("/proveedores/{id}", async (int id, Proveedor datos, Conexion bd, HttpContext ctx, CancellationToken ct) =>
{
    if (id <= 0 || (datos.IdProveedor != 0 && datos.IdProveedor != id)) return Results.BadRequest(new { mensaje = "ID inválido o no coincide con la ruta." });
    if (!TextoValido(datos.Nombre, 100, true) || !TextoValido(datos.Telefono, 20) || !TextoValido(datos.Correo, 100) || !TextoValido(datos.Direccion, 150) || !CorreoValido(datos.Correo)) return Results.BadRequest(new { mensaje = "Revise los campos obligatorios, formato y longitud de los datos." });
    await using var con = bd.CrearConexion(); await con.OpenAsync(ct);
    await using var tx = (SqlTransaction)await con.BeginTransactionAsync(ct);
    using var cmd = Comando("UPDATE Proveedores SET Nombre=@Nombre, Telefono=@Telefono, Correo=@Correo, Direccion=@Direccion WHERE IdProveedor=@id", con, tx);
    cmd.Parameters.AddWithValue("@Nombre", (object?)datos.Nombre?.Trim() ?? DBNull.Value);
    cmd.Parameters.AddWithValue("@Telefono", (object?)datos.Telefono?.Trim() ?? DBNull.Value);
    cmd.Parameters.AddWithValue("@Correo", (object?)datos.Correo?.Trim() ?? DBNull.Value);
    cmd.Parameters.AddWithValue("@Direccion", (object?)datos.Direccion?.Trim() ?? DBNull.Value);
    cmd.Parameters.AddWithValue("@id", id);
    if (await cmd.ExecuteNonQueryAsync(ct) == 0) return Results.NotFound(new { mensaje = "Registro no encontrado." });
    await Registrar(con, tx, Usuario(ctx).IdUsuario, "Proveedores", "Actualizar", "ID: " + id, ct);
    await tx.CommitAsync(ct); return Results.NoContent();
});
app.MapDelete("/proveedores/{id}", async (int id, Conexion bd, HttpContext ctx, CancellationToken ct) =>
    await EliminarRegistro(bd, ctx, id, "DELETE FROM Proveedores WHERE IdProveedor=@id", "Proveedores", "Eliminar", ct));
app.MapGet("/clientes", async (Conexion bd, CancellationToken ct) => Results.Ok(await LeerFilas(bd, "SELECT IdCliente, IdCliente AS Id, Nombre, Cedula, Telefono, Correo, Activo FROM Clientes ORDER BY Nombre", null, ct)));
app.MapGet("/clientes/{id}", async (int id, Conexion bd, CancellationToken ct) => await LeerUno(bd, "SELECT IdCliente, IdCliente AS Id, Nombre, Cedula, Telefono, Correo, Activo FROM Clientes WHERE IdCliente=@id", id, ct));
app.MapPost("/clientes", async (Cliente datos, Conexion bd, HttpContext ctx, CancellationToken ct) =>
{
    if (datos.IdCliente != 0) return Results.BadRequest(new { mensaje = "ID inválido o no coincide con la ruta." });
    if (!TextoValido(datos.Nombre, 100, true) || !TextoValido(datos.Cedula, 20, true) || !TextoValido(datos.Telefono, 20) || !TextoValido(datos.Correo, 100) || !CorreoValido(datos.Correo) || !datos.Nombre.All(c => char.IsLetter(c) || c == ' ' || c == '-' || c == '\'') || !CedulaValida(datos.Cedula)) return Results.BadRequest(new { mensaje = "Revise los campos obligatorios, formato y longitud de los datos." });
    await using var con = bd.CrearConexion(); await con.OpenAsync(ct);
    await using var tx = (SqlTransaction)await con.BeginTransactionAsync(ct);
    using var cmd = Comando("INSERT INTO Clientes (Nombre, Cedula, Telefono, Correo) OUTPUT INSERTED.IdCliente VALUES (@Nombre, @Cedula, @Telefono, @Correo)", con, tx);
    cmd.Parameters.AddWithValue("@Nombre", (object?)datos.Nombre?.Trim() ?? DBNull.Value);
    cmd.Parameters.AddWithValue("@Cedula", (object?)datos.Cedula?.Trim() ?? DBNull.Value);
    cmd.Parameters.AddWithValue("@Telefono", (object?)datos.Telefono?.Trim() ?? DBNull.Value);
    cmd.Parameters.AddWithValue("@Correo", (object?)datos.Correo?.Trim() ?? DBNull.Value);
    int nuevoId = Convert.ToInt32(await cmd.ExecuteScalarAsync(ct));
    await Registrar(con, tx, Usuario(ctx).IdUsuario, "Clientes", "Registrar", "ID: " + nuevoId, ct);
    await tx.CommitAsync(ct);
    return Results.Created($"/clientes/{nuevoId}", new { idCliente = nuevoId });
});
app.MapPut("/clientes/{id}", async (int id, Cliente datos, Conexion bd, HttpContext ctx, CancellationToken ct) =>
{
    if (id <= 0 || (datos.IdCliente != 0 && datos.IdCliente != id)) return Results.BadRequest(new { mensaje = "ID inválido o no coincide con la ruta." });
    if (!TextoValido(datos.Nombre, 100, true) || !TextoValido(datos.Cedula, 20, true) || !TextoValido(datos.Telefono, 20) || !TextoValido(datos.Correo, 100) || !CorreoValido(datos.Correo) || !datos.Nombre.All(c => char.IsLetter(c) || c == ' ' || c == '-' || c == '\'') || !CedulaValida(datos.Cedula)) return Results.BadRequest(new { mensaje = "Revise los campos obligatorios, formato y longitud de los datos." });
    await using var con = bd.CrearConexion(); await con.OpenAsync(ct);
    await using var tx = (SqlTransaction)await con.BeginTransactionAsync(ct);
    using var cmd = Comando("UPDATE Clientes SET Nombre=@Nombre, Cedula=@Cedula, Telefono=@Telefono, Correo=@Correo, Activo=@Activo WHERE IdCliente=@id", con, tx);
    cmd.Parameters.AddWithValue("@Nombre", (object?)datos.Nombre?.Trim() ?? DBNull.Value);
    cmd.Parameters.AddWithValue("@Cedula", (object?)datos.Cedula?.Trim() ?? DBNull.Value);
    cmd.Parameters.AddWithValue("@Telefono", (object?)datos.Telefono?.Trim() ?? DBNull.Value);
    cmd.Parameters.AddWithValue("@Correo", (object?)datos.Correo?.Trim() ?? DBNull.Value);
    cmd.Parameters.AddWithValue("@Activo", datos.Activo);
    cmd.Parameters.AddWithValue("@id", id);
    if (await cmd.ExecuteNonQueryAsync(ct) == 0) return Results.NotFound(new { mensaje = "Registro no encontrado." });
    await Registrar(con, tx, Usuario(ctx).IdUsuario, "Clientes", "Actualizar", "ID: " + id, ct);
    await tx.CommitAsync(ct); return Results.NoContent();
});
app.MapDelete("/clientes/{id}", async (int id, Conexion bd, HttpContext ctx, CancellationToken ct) =>
    await EliminarRegistro(bd, ctx, id, "UPDATE Clientes SET Activo=0 WHERE IdCliente=@id AND Activo=1", "Clientes", "Desactivar", ct));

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
// Usuarios y bitácora: acceso exclusivo del administrador, sin exponer hashes ni sales.
app.MapGet("/usuarios", async (Conexion bd, CancellationToken ct) => Results.Ok(await LeerFilas(bd, "SELECT IdUsuario, NombreCompleto, NombreUsuario, Rol, Activo, FechaCreacion FROM Usuarios ORDER BY IdUsuario", null, ct)));
app.MapGet("/usuarios/{id}", async (int id, Conexion bd, CancellationToken ct) => await LeerUno(bd, "SELECT IdUsuario, NombreCompleto, NombreUsuario, Rol, Activo, FechaCreacion FROM Usuarios WHERE IdUsuario=@id", id, ct));
app.MapPost("/usuarios", async (UsuarioDatos datos, Conexion bd, HttpContext ctx, CancellationToken ct) => await GuardarUsuario(bd, ctx, null, datos, ct));
app.MapPut("/usuarios/{id}", async (int id, UsuarioDatos datos, Conexion bd, HttpContext ctx, CancellationToken ct) => await GuardarUsuario(bd, ctx, id, datos, ct));
app.MapDelete("/usuarios/{id}", async (int id, Conexion bd, HttpContext ctx, CancellationToken ct) =>
{
    if (id <= 0) return Results.BadRequest(new { mensaje = "ID inválido." });
    if (id == Usuario(ctx).IdUsuario) return Results.BadRequest(new { mensaje = "No puede desactivar su propia cuenta." });
    return await EliminarRegistro(bd, ctx, id, "UPDATE Usuarios SET Activo=0 WHERE IdUsuario=@id AND Activo=1", "Usuarios", "Desactivar", ct);
});
app.MapGet("/bitacora", async (DateTime? desde, DateTime? hasta, int? usuario, string? modulo, string? accion, Conexion bd, CancellationToken ct) =>
{
    if ((desde.HasValue && hasta.HasValue && desde.Value.Date > hasta.Value.Date) || hasta?.Date == DateTime.MaxValue.Date || usuario < -1 || modulo?.Length > 50 || accion?.Length > 50)
        return Results.BadRequest(new { mensaje = "Revise las fechas, el usuario y los filtros." });
    await using var con = bd.CrearConexion(); await con.OpenAsync(ct);
    using var cmd = Comando("SELECT TOP (500) b.IdBitacora,b.Fecha,b.IdUsuario,u.NombreUsuario,b.Modulo,b.Accion,b.Descripcion FROM Bitacora b LEFT JOIN Usuarios u ON u.IdUsuario=b.IdUsuario " +
        "WHERE (@desde IS NULL OR b.Fecha>=@desde) AND (@hasta IS NULL OR b.Fecha<@hasta) AND (@usuario=0 OR b.IdUsuario=@usuario OR (@usuario=-1 AND b.IdUsuario IS NULL)) " +
        "AND (@modulo='' OR b.Modulo=@modulo) AND (@accion='' OR b.Accion=@accion) ORDER BY b.IdBitacora DESC", con);
    cmd.Parameters.Add("@desde", System.Data.SqlDbType.DateTime2).Value = (object?)desde?.Date ?? DBNull.Value;
    cmd.Parameters.Add("@hasta", System.Data.SqlDbType.DateTime2).Value = (object?)hasta?.Date.AddDays(1) ?? DBNull.Value;
    cmd.Parameters.AddWithValue("@usuario", usuario ?? 0);
    cmd.Parameters.AddWithValue("@modulo", modulo ?? ""); cmd.Parameters.AddWithValue("@accion", accion ?? "");
    return Results.Ok(await LeerComando(cmd, ct));
});
app.MapGet("/bitacora/filtros", async (Conexion bd, CancellationToken ct) =>
{
    var modulos = await LeerFilas(bd, "SELECT DISTINCT Modulo FROM Bitacora ORDER BY Modulo", null, ct);
    var acciones = await LeerFilas(bd, "SELECT DISTINCT Accion FROM Bitacora ORDER BY Accion", null, ct);
    return Results.Ok(new { modulos, acciones });
});
app.MapGet("/bitacora/{id}", async (int id, Conexion bd, CancellationToken ct) => await LeerUno(bd, "SELECT b.IdBitacora,b.Fecha,b.IdUsuario,u.NombreUsuario,b.Modulo,b.Accion,b.Descripcion FROM Bitacora b LEFT JOIN Usuarios u ON u.IdUsuario=b.IdUsuario WHERE b.IdBitacora=@id", id, ct));

// Ventas: registrar una factura y su detalle de forma atómica. El historial no se modifica ni elimina.
app.MapGet("/ventas", async (Conexion bd, CancellationToken ct) => Results.Ok(await LeerFilas(bd, "SELECT f.IdFactura,f.NumeroFactura,f.Fecha,f.IdCliente,c.Nombre AS Cliente,f.IdUsuario,f.Subtotal,f.ImpuestoTotal,f.Total FROM Facturas f LEFT JOIN Clientes c ON c.IdCliente=f.IdCliente ORDER BY f.IdFactura DESC", null, ct)));
app.MapGet("/ventas/{id}", async (int id, Conexion bd, CancellationToken ct) =>
{
    if (id <= 0) return Results.BadRequest(new { mensaje = "ID inválido." });
    var facturas = await LeerFilas(bd, "SELECT IdFactura,NumeroFactura,Fecha,IdCliente,IdUsuario,Subtotal,ImpuestoTotal,Total FROM Facturas WHERE IdFactura=@id", id, ct);
    if (facturas.Count == 0) return Results.NotFound(new { mensaje = "Factura no encontrada." });
    var detalles = await LeerFilas(bd, "SELECT d.IdDetalle,d.IdProducto,p.Nombre AS Producto,d.Cantidad,d.PrecioUnitario,d.Descuento,d.TasaImpuestoAplicada,d.ImpuestoLinea FROM DetalleFactura d JOIN Productos p ON p.IdProducto=d.IdProducto WHERE d.IdFactura=@id ORDER BY d.IdDetalle", id, ct);
    return Results.Ok(new { factura = facturas[0], detalles });
});
app.MapPost("/ventas", async (VentaDatos datos, Conexion bd, HttpContext ctx, CancellationToken ct) => await RegistrarVenta(bd, ctx, datos, ct));
app.MapPut("/ventas/{id}", (int id) => Results.Json(new { mensaje = "Las facturas registradas no se modifican." }, statusCode: 405));
app.MapDelete("/ventas/{id}", (int id) => Results.Json(new { mensaje = "Las facturas registradas no se eliminan." }, statusCode: 405));

app.Run();

static SqlCommand Comando(string sql, SqlConnection con, SqlTransaction? tx = null) => new SqlCommand(sql, con, tx) { CommandTimeout = 7 };
static Task Error(HttpContext ctx, int codigo, string mensaje) => Results.Json(new { mensaje }, statusCode: codigo).ExecuteAsync(ctx);
static string ObtenerToken(HttpContext ctx) { string cabecera = ctx.Request.Headers.Authorization.ToString(); return cabecera.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase) ? cabecera[7..].Trim() : ""; }
// Origen declarado para distinguir las demostraciones; no interviene en la autorización.
static string Origen(HttpContext ctx) => ctx.Request.Headers["X-Cliente"].ToString() == "WinForms" ? "[WinForms]" : "[Web/API]";
static UsuarioSesion Usuario(HttpContext ctx) => (UsuarioSesion)ctx.Items["Usuario"]!;
static async Task Registrar(SqlConnection con, SqlTransaction? tx, int? id, string modulo, string accion, string descripcion, CancellationToken ct)
{
    using var cmd = Comando("INSERT INTO Bitacora (IdUsuario,Modulo,Accion,Descripcion) VALUES (@id,@modulo,@accion,@descripcion)", con, tx);
    cmd.Parameters.Add("@id", System.Data.SqlDbType.Int).Value = (object?)id ?? DBNull.Value; cmd.Parameters.AddWithValue("@modulo", modulo); cmd.Parameters.AddWithValue("@accion", accion); cmd.Parameters.AddWithValue("@descripcion", descripcion); await cmd.ExecuteNonQueryAsync(ct);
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


// Utilidades ADO.NET para los módulos adicionales. Las consultas son fijas y los valores parametrizados.
static async Task<List<Dictionary<string, object?>>> LeerFilas(Conexion bd, string consulta, int? id, CancellationToken ct)
{
    await using var con = bd.CrearConexion(); await con.OpenAsync(ct);
    using var cmd = Comando(consulta, con);
    if (id.HasValue) cmd.Parameters.AddWithValue("@id", id.Value);
    return await LeerComando(cmd, ct);
}
static async Task<List<Dictionary<string, object?>>> LeerComando(SqlCommand cmd, CancellationToken ct)
{
    var lista = new List<Dictionary<string, object?>>();
    await using var lector = await cmd.ExecuteReaderAsync(ct);
    while (await lector.ReadAsync(ct))
    {
        var fila = new Dictionary<string, object?>();
        for (int i = 0; i < lector.FieldCount; i++)
        {
            string nombre = lector.GetName(i);
            fila[char.ToLowerInvariant(nombre[0]) + nombre[1..]] = lector.IsDBNull(i) ? null : lector.GetValue(i);
        }
        lista.Add(fila);
    }
    return lista;
}
static async Task<IResult> LeerUno(Conexion bd, string consulta, int id, CancellationToken ct)
{
    if (id <= 0) return Results.BadRequest(new { mensaje = "ID inválido." });
    var lista = await LeerFilas(bd, consulta, id, ct);
    return lista.Count == 0 ? Results.NotFound(new { mensaje = "Registro no encontrado." }) : Results.Ok(lista[0]);
}
static bool TextoValido(string? texto, int max, bool obligatorio = false) =>
    (!obligatorio || !string.IsNullOrWhiteSpace(texto)) && (texto == null || (texto.Length <= max && !texto.Any(char.IsControl)));
static bool CorreoValido(string? correo) => string.IsNullOrWhiteSpace(correo) || (System.Net.Mail.MailAddress.TryCreate(correo.Trim(), out var direccion) && direccion.Address == correo.Trim());
static bool CedulaValida(string cedula) => cedula.Length >= 5 && cedula.Split('-').Length == 3 && cedula.Split('-').All(p => p.Length > 0 && p.All(char.IsLetterOrDigit));
static async Task<IResult> EliminarRegistro(Conexion bd, HttpContext ctx, int id, string consulta, string modulo, string accion, CancellationToken ct)
{
    if (id <= 0) return Results.BadRequest(new { mensaje = "ID inválido." });
    await using var con = bd.CrearConexion(); await con.OpenAsync(ct);
    await using var tx = (SqlTransaction)await con.BeginTransactionAsync(ct);
    using var cmd = Comando(consulta, con, tx); cmd.Parameters.AddWithValue("@id", id);
    if (await cmd.ExecuteNonQueryAsync(ct) == 0) return Results.NotFound(new { mensaje = "Registro no encontrado o inactivo." });
    await Registrar(con, tx, Usuario(ctx).IdUsuario, modulo, accion, "ID: " + id + (modulo == "Usuarios" ? " " + Origen(ctx) : ""), ct);
    await tx.CommitAsync(ct); return Results.NoContent();
}
static async Task<IResult> GuardarUsuario(Conexion bd, HttpContext ctx, int? id, UsuarioDatos datos, CancellationToken ct)
{
    if (id is <= 0 || (datos.IdUsuario != 0 && datos.IdUsuario != id)) return Results.BadRequest(new { mensaje = "ID inválido o no coincide con la ruta." });
    if (!TextoValido(datos.NombreCompleto,100,true) || !TextoValido(datos.NombreUsuario,50,true) || datos.Rol is not ("Administrador" or "Vendedor")) return Results.BadRequest(new { mensaje = "Revise nombre, usuario y rol." });
    bool cambiarClave = !string.IsNullOrEmpty(datos.Contrasena);
    if ((!id.HasValue || cambiarClave) && (string.IsNullOrWhiteSpace(datos.Contrasena) || datos.Contrasena.Length < 8 || datos.Contrasena.Length > 256)) return Results.BadRequest(new { mensaje = "La contraseña debe tener entre 8 y 256 caracteres." });
    if (id == Usuario(ctx).IdUsuario && (!datos.Activo || datos.Rol != "Administrador")) return Results.BadRequest(new { mensaje = "No puede desactivar su cuenta ni quitarse el rol administrador." });
    await using var con = bd.CrearConexion(); await con.OpenAsync(ct);
    await using var tx = (SqlTransaction)await con.BeginTransactionAsync(ct);
    string sql = id.HasValue ? "UPDATE Usuarios SET NombreCompleto=@nombre,NombreUsuario=@usuario,Rol=@rol,Activo=@activo" + (cambiarClave ? ",ContrasenaHash=@hash,Sal=@sal,Iteraciones=100000" : "") + " WHERE IdUsuario=@id" : "INSERT INTO Usuarios (NombreCompleto,NombreUsuario,Rol,Activo,ContrasenaHash,Sal,Iteraciones) OUTPUT INSERTED.IdUsuario VALUES (@nombre,@usuario,@rol,@activo,@hash,@sal,100000)";
    using var cmd = Comando(sql, con, tx);
    cmd.Parameters.AddWithValue("@nombre", datos.NombreCompleto.Trim()); cmd.Parameters.AddWithValue("@usuario", datos.NombreUsuario.Trim()); cmd.Parameters.AddWithValue("@rol", datos.Rol); cmd.Parameters.AddWithValue("@activo", datos.Activo);
    if (!id.HasValue || cambiarClave)
    {
        byte[] sal = RandomNumberGenerator.GetBytes(16);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(datos.Contrasena!, sal, 100000, HashAlgorithmName.SHA256, 32);
        cmd.Parameters.AddWithValue("@sal", sal); cmd.Parameters.AddWithValue("@hash", hash);
    }
    int nuevoId;
    if (id.HasValue)
    {
        cmd.Parameters.AddWithValue("@id", id.Value);
        if (await cmd.ExecuteNonQueryAsync(ct) == 0) return Results.NotFound(new { mensaje = "Usuario no encontrado." });
        nuevoId = id.Value;
    }
    else nuevoId = Convert.ToInt32(await cmd.ExecuteScalarAsync(ct));
    await Registrar(con, tx, Usuario(ctx).IdUsuario, "Usuarios", id.HasValue ? "Actualizar" : "Registrar", "ID: " + nuevoId + " " + Origen(ctx), ct);
    await tx.CommitAsync(ct);
    return id.HasValue ? Results.NoContent() : Results.Created($"/usuarios/{nuevoId}", new { idUsuario = nuevoId });
}
static async Task<IResult> RegistrarVenta(Conexion bd, HttpContext ctx, VentaDatos datos, CancellationToken ct)
{
    if (datos.IdCliente is <= 0 || datos.Detalles == null || datos.Detalles.Count is < 1 or > 50 || datos.Detalles.Any(d => d == null || d.IdProducto <= 0 || d.Cantidad <= 0 || d.Descuento < 0 || d.Descuento != decimal.Round(d.Descuento,2))) return Results.BadRequest(new { mensaje = "Revise cliente, productos, cantidades y descuentos (1 a 50 líneas)." });
    if (datos.Detalles.Select(d => d!.IdProducto).Distinct().Count() != datos.Detalles.Count) return Results.BadRequest(new { mensaje = "Agrupe las cantidades de cada producto en una sola línea." });
    await using var con = bd.CrearConexion(); await con.OpenAsync(ct);
    await using var tx = (SqlTransaction)await con.BeginTransactionAsync(ct);
    // Mismo patrón de numeración que WinForms; evita duplicados entre ambos clientes.
    using var numerar = Comando("SELECT COALESCE(MAX(TRY_CONVERT(bigint,SUBSTRING(NumeroFactura,5,11))),0) FROM Facturas WITH (TABLOCKX,HOLDLOCK) WHERE NumeroFactura LIKE 'FAC-[0-9]%' AND SUBSTRING(NumeroFactura,5,11) NOT LIKE '%[^0-9]%'",con,tx);
    long siguiente = Convert.ToInt64(await numerar.ExecuteScalarAsync(ct)) + 1;
    if (siguiente > 99999999999L) return Results.Conflict(new { mensaje = "Numeración agotada." });
    string numero = "FAC-" + siguiente.ToString("D6", System.Globalization.CultureInfo.InvariantCulture);
    var lineas = new List<(LineaVenta datos, decimal precio, decimal tasa, decimal impuesto)>();
    decimal subtotal = 0, impuestoTotal = 0;
    foreach (var entrada in datos.Detalles.OrderBy(d => d!.IdProducto))
    {
        var d = entrada!;
        using var cmd = Comando("SELECT PrecioVenta,TasaImpuesto,Stock FROM Productos WITH (UPDLOCK,HOLDLOCK) WHERE IdProducto=@id AND Activo=1",con,tx);
        cmd.Parameters.AddWithValue("@id",d.IdProducto);
        decimal precio,tasa;
        await using (var lector = await cmd.ExecuteReaderAsync(ct))
        {
            if (!await lector.ReadAsync(ct)) return Results.BadRequest(new { mensaje = "Producto inexistente o inactivo: " + d.IdProducto });
            if (lector.GetInt32(2) < d.Cantidad) return Results.Conflict(new { mensaje = "Stock insuficiente: " + d.IdProducto });
            precio=lector.GetDecimal(0); tasa=lector.GetDecimal(1);
        }
        decimal bruto = precio*d.Cantidad;
        if (d.Descuento > bruto) return Results.BadRequest(new { mensaje = "El descuento supera el importe del producto." });
        decimal neto = bruto-d.Descuento;
        decimal impuesto = decimal.Round(neto*tasa/100,2,MidpointRounding.AwayFromZero);
        subtotal += neto; impuestoTotal += impuesto;
        if (subtotal+impuestoTotal > 99999999.99m || d.Descuento > 99999999.99m) return Results.BadRequest(new { mensaje = "El importe excede el máximo admitido." });
        lineas.Add((d,precio,tasa,impuesto));
    }
    using var factura = Comando("INSERT INTO Facturas (NumeroFactura,IdCliente,IdUsuario,Subtotal,ImpuestoTotal,Total) OUTPUT INSERTED.IdFactura SELECT @numero,@cliente,@usuario,@subtotal,@impuesto,@total WHERE EXISTS (SELECT 1 FROM Usuarios WITH (UPDLOCK) WHERE IdUsuario=@usuario AND Activo=1) AND (@cliente IS NULL OR EXISTS (SELECT 1 FROM Clientes WITH (UPDLOCK) WHERE IdCliente=@cliente AND Activo=1))",con,tx);
    factura.Parameters.AddWithValue("@numero",numero); factura.Parameters.Add("@cliente",System.Data.SqlDbType.Int).Value=(object?)datos.IdCliente ?? DBNull.Value;
    factura.Parameters.AddWithValue("@usuario",Usuario(ctx).IdUsuario); factura.Parameters.AddWithValue("@subtotal",subtotal); factura.Parameters.AddWithValue("@impuesto",impuestoTotal); factura.Parameters.AddWithValue("@total",subtotal+impuestoTotal);
    var resultado=await factura.ExecuteScalarAsync(ct);
    if (resultado == null || resultado == DBNull.Value) return Results.BadRequest(new { mensaje = "Cliente o usuario no activo." });
    int idFactura=Convert.ToInt32(resultado);
    foreach (var linea in lineas)
    {
        using var stock=Comando("UPDATE Productos SET Stock=Stock-@cantidad WHERE IdProducto=@id AND Activo=1 AND Stock>=@cantidad",con,tx);
        stock.Parameters.AddWithValue("@cantidad",linea.datos.Cantidad); stock.Parameters.AddWithValue("@id",linea.datos.IdProducto);
        if (await stock.ExecuteNonQueryAsync(ct)==0) return Results.Conflict(new { mensaje = "Cambió el inventario." });
        using var detalle=Comando("INSERT INTO DetalleFactura (IdFactura,IdProducto,Cantidad,PrecioUnitario,Descuento,TasaImpuestoAplicada,ImpuestoLinea) VALUES (@factura,@producto,@cantidad,@precio,@descuento,@tasa,@impuesto)",con,tx);
        detalle.Parameters.AddWithValue("@factura",idFactura); detalle.Parameters.AddWithValue("@producto",linea.datos.IdProducto); detalle.Parameters.AddWithValue("@cantidad",linea.datos.Cantidad); detalle.Parameters.AddWithValue("@precio",linea.precio); detalle.Parameters.AddWithValue("@descuento",linea.datos.Descuento); detalle.Parameters.AddWithValue("@tasa",linea.tasa); detalle.Parameters.AddWithValue("@impuesto",linea.impuesto);
        await detalle.ExecuteNonQueryAsync(ct);
    }
    await Registrar(con,tx,Usuario(ctx).IdUsuario,"Ventas","Registrar","Factura registrada: " + numero,ct);
    await tx.CommitAsync(ct);
    return Results.Created($"/ventas/{idFactura}",new { idFactura, numeroFactura=numero,subtotal,impuestoTotal,total=subtotal+impuestoTotal });
}
