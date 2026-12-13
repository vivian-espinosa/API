# Desarrollo de Software IV — Persona 2

Base: rama `dsiv-persona2` sobre `main` (merge `eaffa92`, parte de la Persona 1 ya integrada).
Alcance: **Categorías y Proveedores conectados a la API**, pruebas de los dos CRUD en escritorio y web,
pantalla de reposición agrupada por proveedor y reporte exportable **Catálogo por categoría**.

## Alcance y arquitectura

- WinForms sigue en .NET Framework 4.7.2; no se agregó ningún paquete NuGet. Todo el acceso a datos
  de estos módulos usa `ClienteApi.Peticion<T>(HttpMethod.Get/Post/Put/Delete, ruta, datos)` con el
  token de `Sesion`, como exige el enunciado (el escritorio habla con la API por HTTP/JSON).
- **La API es el único componente que consulta SQL Server.** Se retiró el acceso directo a SQL de
  Categorías y Proveedores y también las llamadas al registro SQL de bitácora: la auditoría de estos
  módulos la hace la API (`Registrar`, `Actualizar`, `Eliminar` en `Program.cs`), sin duplicarla.
- No se modificó la API, la página web, `ClienteApi.cs`, `App.config`, `Sesion.cs` ni los archivos
  de la Persona 1.

## Archivos modificados

| Archivo | Cambio |
|---|---|
| `DatosBD\CategoriaBD.cs` | Reescrito sin SQL: `GET/POST/PUT/DELETE /categorias` por HttpClient. Se conservan `Listar`, `Insertar`, `Actualizar` y `Eliminar` para que `frmProductos.cs` siga compilando; se agregan las versiones `async` (`ListarAsync`, `InsertarAsync`, `ActualizarAsync`, `EliminarAsync`). |
| `DatosBD\ProveedorBD.cs` | Igual que el anterior con `/proveedores`. |
| `Forms\frmCategorias.cs` | Migrado a `async/await` con el patrón `Ejecutar()` de la Persona 1; errores desde la API (`ExcepcionApi`); eliminado `System.Data.SqlClient`; nuevo botón **Exportar catálogo por categoría (CSV)**. |
| `Forms\frmCategorias.Designer.cs` | Botón `btnReporte` (CSV). |
| `Forms\frmProveedores.cs` | Migrado a `async/await`; errores desde la API; eliminado `System.Data.SqlClient`. |
| `Forms\frmProveedores.Designer.cs` | **Conexión de los eventos que faltaban**: `Load`, `btnGuardar`, `btnEditar`, `btnEliminar`, `btnLimpiar`, `txtBuscar.TextChanged` y `dgvProveedores.CellClick` no estaban conectados en ninguna versión (ni en el Proyecto #1), por lo que los botones de Proveedores no respondían. |
| `Forms\frmPrincipal.cs` / `.Designer.cs` | Nuevo botón **Reposición** en el menú lateral. |
| `RefugiodelLector.csproj` | Registro de los archivos nuevos. |

## Archivos nuevos

| Archivo | Contenido |
|---|---|
| `Forms\frmReposicion.cs` | Pantalla de reposición: trae `GET /proveedores`, `GET /categorias` y `GET /productos`, agrupa los productos por proveedor, marca **Reponer** cuando `stock ≤ umbral` (por defecto 5, ajustable) y permite exportar CSV. |
| `Forms\frmReposicion.Designer.cs` | Diseño de la pantalla (sin resx, igual que `frmBitacora`). |
| `DSIV_PERSONA2.md` | Este documento. |

## Cómo ejecutar y probar

1. Abrir `RefugioDelLector_Integrado.sln` en Visual Studio y compilar la solución.
2. Iniciar `RefugioApi` con el perfil **https** (`https://localhost:7001`); la página web se sirve
   desde la misma API. No hace falta recrear la base: se usa la instancia SQL Express existente.
3. Iniciar el proyecto de escritorio `RefugiodelLector` y entrar con una cuenta existente.

### Matriz de pruebas — Categorías y Proveedores

| Caso | Resultado esperado |
|---|---|
| Abrir Categorías / Proveedores | Listado cargado desde `GET /categorias` y `GET /proveedores` |
| Buscar por texto | Filtra el listado en el escritorio |
| Crear registro | `POST` → mensaje de guardado → aparece al re-consultar |
| Duplicar el nombre | `409` de la API → mensaje, no se duplica |
| Editar | `PUT /{id}` → mensaje de actualizado → el listado refleja el cambio |
| ID inexistente | `404` → "El registro ya no existe. Actualice el listado." |
| Eliminar sin productos | `DELETE` → confirmación → desaparece del listado (borrado físico) |
| Eliminar con productos asociados | `400` de la API → "No puede eliminar … porque tiene productos asociados." |
| Campos vacíos o de más caracteres | Validación en pantalla; la API también valida (`400`) |
| API detenida | Mensaje de conexión, sin excepciones sin controlar |
| **Bitácora** | Como administrador, en Bitácora aparecen `Categorias`/`Proveedores` con acciones `Registrar`, `Actualizar` y `Eliminar`, origen `[WinForms]` |
| **Web** | Los mismos CRUD probados en el sitio (`/categorias`, `/proveedores`); la bitácora de esos casos queda con origen `[Web/API]` |

### Reporte: Catálogo por categoría

Botón **"Exportar catálogo por categoría (CSV)"** en la pantalla de Categorías.
CSV UTF-8 con BOM y separador punto y coma, columnas:
`Categoría;Código;Producto;Tipo;Precio;Stock;Proveedor`, ordenado por categoría y luego por producto
(solo productos activos). Se arma con `GET /categorias`, `GET /productos` y `GET /proveedores`.

### Pantalla de reposición (funcionalidad específica)

Botón **Reposición** en el menú principal.
- Lista los productos agrupados por proveedor (orden: proveedor, luego producto).
- Filtra por proveedor con el cuadro combinado.
- Marca en rojo **Reponer** cuando `stock ≤ umbral` (cuadro numérico, por defecto 5).
- Muestra el resumen: total de productos en pantalla y cuántos requieren reposición.
- **Actualizar** vuelve a consultar la API; **Exportar CSV** guarda lo que se ve
  (`Proveedor;Código;Producto;Categoría;Stock;Acción`).

## Nota para la Persona 3 (Evelin) y la Persona 4 (Larry)

**Defecto heredado del Proyecto #1:** en `frmProductos` (Evelin) y `frmClientes` (Larry)
**ningún evento está conectado** en el `.Designer.cs` (`Load`, `btnGuardar`, `btnEditar`,
`btnEliminar`/`btnDesactivar`, `btnLimpiar`, `txtBuscar.TextChanged`, `dgv.CellClick`).
Es decir, esos botones no responden al hacer clic. En Proveedores estaba igual y aquí se corrigió;
falta corregirlos en Productos y Clientes (agregar las líneas `+=` en su `InitializeComponent`).

`CategoriaBD.cs` y `ProveedorBD.cs` **ya no usan SQL**: ahora consumen la API por HttpClient.
`frmProductos.cs` sigue funcionando porque se conservaron los métodos `Listar`, `Insertar`,
`Actualizar` y `Eliminar`.
Cuando migres Productos a `ClienteApi.Peticion<T>`:

1. Deja de usar `CategoriaBD` y `ProveedorBD` (o usa solo sus métodos `*Async`, que ya van por HTTP).
2. Retira `ProductoBD.cs` con SQL directo y sus llamadas a `BitacoraBD.Registrar`.
3. En ese momento se pueden eliminar `ConexionBD.cs`, `CategoriaBD.cs`, `ProveedorBD.cs`,
   `BitacoraBD.Registrar` y los demás `*BD` con SQL, dejando **solo la API** hablando con la base.

## Coordinación del equipo

- Este cambio se aplica en la rama `dsiv-persona2` sobre `main` sincronizado; no se reemplazan
  archivos de los compañeros.
- No subir `.vs`, `bin`, `obj` ni credenciales.
- Pendientes del equipo: Productos, Clientes y Ventas en escritorio, alerta de stock bajo,
  los demás reportes y la prueba integrada de los cuatro.
