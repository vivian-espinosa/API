# Refugio del Lector — Semestral integrado

Esta versión sincroniza el código entregado en el RAR del equipo con la rama main de GitHub (snapshot 51d4b72773b87fdb3f9d6a24e81d403364960139). Conserva los cambios del grupo y recupera los ajustes de ejecución y Swagger de la versión anterior. No se incluyen bin, obj ni .vs.

## Abrir y ejecutar
1. Abrir `RefugioDelLector_Integrado.sln` en Visual Studio 2026. Requiere SDK .NET 10, carga ASP.NET/web, escritorio .NET y .NET Framework 4.7.2 para WinForms.
2. Mantener la base `RefugioDelLector` existente. **No ejecutar de nuevo el script SQL original: elimina y recrea tablas.** La cadena por defecto usa `.\SQLEXPRESS`, igual que el repositorio previo y `RefugiodelLector/App.config`. Si la instancia local es distinta (por ejemplo `MSSQLSERVER05`), ajustar ambas cadenas localmente. La API también acepta la variable de entorno `ConnectionStrings__miBD` (no subir credenciales).
3. Restaurar NuGet, recompilar y seleccionar `RefugioApi` como proyecto de inicio. Perfil `https` (HTTPS 7001 y HTTP 5001) o `http` (HTTP 5001). El archivo de perfiles del RAR mantiene `launchBrowser: false`, así que abrir manualmente `https://localhost:7001/` y `https://localhost:7001/swagger` (o las equivalentes HTTP 5001).
4. Alternativa desde PowerShell, en la raíz del proyecto: `dotnet run --project RefugioApi/RefugioApi.csproj --launch-profile https`. Se conserva `UseAppHost=false`; no desactivar la seguridad de Windows. Si hay un error de certificado de desarrollo, comprobar `dotnet dev-certs https --trust`.
5. Iniciar sesión con los usuarios existentes en SQL Server. Reiniciar el servidor invalida los tokens anteriores.

## Frontend entregado
- `RefugioApi/wwwroot/` contiene la web servida por ASP.NET Core: login, menú según rol, siete páginas de módulos, JavaScript por módulo, CRUD, ventas, bitácora, validaciones y carga/descarga de JPG/PNG.
- `Sitio-Web/` es la segunda copia entregada por el grupo, idéntica para los archivos del frontend. Se puede servir con Live Server (puerto 5500); en este caso la API debe estar escuchando en `http://localhost:5001`. Para evitar divergencias, editar la copia de `wwwroot` y sincronizar los archivos web compartidos en `Sitio-Web` si se utiliza esa modalidad. El script de timeout de Swagger es exclusivo de `wwwroot/js/`.
- `PRUEBAS.md` es el documento original de pruebas del grupo; sus resultados históricos no son resultados de una nueva ejecución.

## Rutas de la API
| Ruta | Métodos | Notas |
|---|---|---|
| /productos | GET, POST; GET/PUT/DELETE por ID | Conserva imagen y borrado lógico |
| /categorias | GET, POST; GET/PUT/DELETE por ID | Elimina solo si no hay referencias; incluye id e idCategoria |
| /proveedores | GET, POST; GET/PUT/DELETE por ID | Elimina solo si no hay referencias; incluye id e idProveedor |
| /clientes | GET, POST; GET/PUT/DELETE por ID | Desactivación lógica; listado incluye activos e inactivos |
| /usuarios | GET, POST; GET/PUT/DELETE por ID | Administrador; PBKDF2; no permite desactivar o degradar la propia cuenta |
| /ventas | GET, POST; GET por ID | Venta atómica, calcula importes en servidor, controla stock; PUT/DELETE devuelven 405 |
| /bitacora | GET; GET por ID | Administrador; solo lectura, últimos 500 |


## Dependencias NuGet
Se corrigieron las dos advertencias NU1902 y NU1903 registradas en el project.assets.json original para System.Security.Cryptography.Pkcs 9.0.4 (GHSA-2fmv-rv2c-59x7 y GHSA-846f-f764-76mx). Los avisos de Microsoft indican la corrección en 9.0.21; se fija 9.0.23. SqlClient 6.1.3 pasa a 6.1.7 y Swashbuckle 6.6.2 a 6.9.0, conservando sus versiones mayores. SkiaSharp 4.155.3 (MIT) es una dependencia adicional para decodificar y recodificar imágenes. Es compatible con .NET 10 e incluye dependencias nativas de Windows. No se desactivan los avisos de NuGet; auditoría directa y transitiva habilitada.

En la terminal de Visual Studio abierta en la carpeta de la solución:
```
dotnet restore RefugioApi/RefugioApi.csproj
dotnet list RefugioApi/RefugioApi.csproj package --vulnerable --include-transitive
dotnet build RefugioApi/RefugioApi.csproj
```
La restauración real y el resultado de auditoría deben comprobarse en Windows con acceso a NuGet. No se promete ausencia de toda vulnerabilidad futura. Conviene mantener actualizado el SDK/runtime .NET 10 y Windows.

Referencias de las versiones y avisos:
- https://github.com/advisories/GHSA-2fmv-rv2c-59x7
- https://github.com/advisories/GHSA-846f-f764-76mx
- https://www.nuget.org/packages/System.Security.Cryptography.Pkcs/9.0.23
- https://www.nuget.org/packages/Microsoft.Data.SqlClient/6.1.7
- https://www.nuget.org/packages/Swashbuckle.AspNetCore/6.9.0
- https://www.nuget.org/packages/SkiaSharp/4.155.3

## Persona 1: API
Se mantiene Minimal API (.NET 10) con MapGet/MapPost/MapPut/MapDelete en Program.cs, modelos independientes, consultas parametrizadas ADO.NET, SQL Server, Swagger, código en español, login por token Bearer y bitácora. Las operaciones SQL usan async/await y CancellationToken; conexión 5 s, comando 7 s y límite cooperativo de petición de 20 s. Swagger configura timeout de 25 s y el cliente de autenticación web aborta las peticiones a 26 s. No se reintentan automáticamente escrituras. Una interrupción puede dejar incierto si una escritura llegó a confirmarse: consultar antes de repetir.

- GET /productos y GET /productos/{id}; POST /productos; PUT /productos/{id}; DELETE /productos/{id} (desactivación lógica). GET /categorias y /proveedores. POST /login, GET /sesion, POST /logout.
- POST /productos/{id}/imagen (multipart/form-data; campo archivo); GET /productos/{id}/imagen (?descargar=true para descargar).
- Validación de JSON y tipos, IDs positivos, campos requeridos, límites de texto, precio y stock, decimales, ITBMS, referencias, código único y ruta segura. PUT rechaza ID del cuerpo distinto al de la URL si se envía; un ID válido de otro producto no puede reconocerse como equivocación si no se aporta el ID esperado. DELETE es lógico.
- Respuestas 400, 401, 403, 404, 405, 409, 413, 415, 429, 500, 503 y 504 según el caso. Se evita enviar detalles internos de excepciones al navegador. Swagger documenta códigos principales.
- Sesiones de dos horas, token aleatorio, usuario y rol activos comprobados por petición, comparación de hash en tiempo constante, 20 intentos de login por minuto por IP (entorno local). Ambos roles pueden gestionar productos, como en el WinForms original; Usuarios y Bitácora son endpoints exclusivos de Administrador. CORS limitado a los orígenes configurados de localhost:5500 y 127.0.0.1:5500. No deshabilitar auditoría ni seguridad del navegador.

## Alcance y verificación de esta sincronización
Se conserva el SQL y WinForms originales; WinForms todavía accede directamente a SQL Server. La sincronización no añade reportes ni alertas nuevos. Se preservan las dependencias y validaciones de servidor. Se verificaron la sintaxis JavaScript y las referencias locales de recursos HTML, no la compilación C#, la auditoría en vivo de NuGet ni la ejecución con SQL Server. Para verificar el CRUD y permisos usar `PRUEBAS.md` y Swagger. No es una certificación de seguridad.
