# Refugio del Lector — Personas 1 y 2 — entrega delimitada
ANTES DE EJECUTAR, CAMBIEN "ConnectionStrings": {"miBD": "Server=.\\MSSQLSERVER05;Database=RefugioDelLector;Integrated Security=True;TrustServerCertificate=True;"}, POR "ConnectionStrings": {"miBD": "Server=.\\SQLEXPRESS;Database=RefugioDelLector;Integrated Security=True;TrustServerCertificate=True;"},

## Abrir y ejecutar sin perder datos
1. Cerrar la API y Visual Studio de la versión anterior. Extraer este ZIP en una carpeta nueva. Abrir `RefugioDelLector_Integrado.sln` con Visual Studio 2026; requiere .NET 10 SDK y ASP.NET/web, más escritorio .NET y .NET Framework 4.7.2 para el WinForms original.
2. Mantener la base `RefugioDelLector` actual. **No ejecutar nuevamente el script SQL original:** elimina y recrea tablas. No se requiere migración SQL. Si se modificó la instancia, mantener la cadena `miBD` en `RefugioApi/appsettings.json` y `RefugiodelLector/App.config`.
3. Clic derecho en la solución > Restaurar paquetes NuGet. En `Compilar` > `Recompilar solución`. Seleccionar `RefugioApi` como proyecto de inicio y perfil `http`. Ejecutar con el botón verde. Swagger queda disponible en http://localhost:5001/swagger. En VS Code, abre la carpeta Sitio-Web en la raíz del proyecto, haz clic derecho en index.html y elige Open with Live Server (puerto 5500). La página se conecta a la API en http://localhost:5001.
4. Las credenciales existentes siguen funcionando. No reutilizar contraseñas de demostración fuera del proyecto local. Reiniciar la API invalida tokens anteriores; iniciar sesión de nuevo.
5. En caso de problemas de certificado local, `dotnet dev-certs https --trust`. Si aparece un error de dependencias, revisar la lista de errores antes de cambiar paquetes.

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
- Sesiones de dos horas, token aleatorio, usuario y rol activos comprobados por petición, comparación de hash en tiempo constante, 20 intentos de login por minuto por IP (entorno local). Ambos roles pueden gestionar productos, como en el WinForms original; Usuarios y Bitácora no son endpoints de este módulo web. CORS limitado a los orígenes configurados de localhost:5500 y 127.0.0.1:5500. No deshabilitar auditoría ni seguridad del navegador.

## Persona 2: interfaz y autenticación
- HTML y CSS responsivos, formulario de login, panel de productos, estructura del buscador, tabla y formulario de registro/edición, selector JPG/PNG, espacio de vista previa y botón de descarga. Se conserva el ajuste visual de la tabla.
- JavaScript implementa únicamente login, logout, token en memoria, mensajes de autenticación, tiempo límite y bloqueo del panel sin sesión. Un login válido muestra el panel, pero no consulta ni modifica productos. No se simulan registros.
- El contenedor `contenidoCrud` lleva `inert` y el botón `nuevo` está deshabilitado para no permitir acciones incompletas. Esto no sustituye la autorización de la API, que se conserva.
- Los endpoints de imágenes y sus validaciones de servidor se mantienen. La interfaz tiene los controles visuales, pero no ejecuta carga, vista previa ni descarga hasta la integración de Persona 3 y las validaciones de Persona 4.
- La carpeta compartida `RefugiodelLector/Imagenes` y la adaptación de WinForms se conservan. La base guarda `Imagenes\\archivo.ext`. No borrar los archivos existentes.

## Entrega a Persona 3
Implementar peticiones fetch para GET/POST/PUT/DELETE de Productos, consulta de categorías y proveedores, renderizado de filas, búsqueda, carga de datos al editar, actualización del listado y mensajes de resultados. Integrar el selector de imágenes con POST multipart al endpoint de imagen después de obtener el ID de producto, y GET de imagen para vista previa guardada/descarga. No repetir automáticamente escrituras tras un timeout; consultar primero. La función `peticion` existente sirve como transporte autenticado, sin operaciones CRUD implementadas. Conectar las acciones a los IDs existentes del HTML. Al terminar, retirar `inert` de `contenidoCrud`, habilitar `nuevo`, ocultar `estadoIntegracion` y quitar el texto temporal de `cantidad`. Conservar el bloqueo de sesión y la API.

## Entrega a Persona 4
Implementar validaciones de formularios de producto y archivos en el navegador, casos de error y pruebas integradas, revisión responsiva, empaquetado final del equipo y ensayo de sustentación. Las validaciones de servidor se mantienen como responsabilidad de Persona 1. El login conserva sus controles básicos de entrada y gestión de errores por ser responsabilidad de Persona 2.

## Verificación y alcance
Se conserva la API reforzada, sus paquetes, configuración, SQL original y WinForms de la versión anterior. Solo se separó el trabajo de frontend y se retiró la carpeta de pruebas integradas. `RefugioApi.http` conserva ejemplos básicos de uso de la API siguiendo el material docente. No es el ZIP final del grupo: la web todavía no ejecuta CRUD y WinForms todavía accede directamente a SQL Server. La migración de WinForms a HttpClient, cinco módulos, reportes y notificaciones siguen fuera de esta entrega. La compilación C#, la restauración y auditoría NuGet, las pruebas SQL y el navegador real siguen pendientes de comprobar en Windows. No constituye una certificación de seguridad para producción.

## Práctica guiada de la API

La API sigue el ejemplo de ASP.NET Core Minimal API de la clase. El modelo de productos está en Producto.cs, la conexión a SQL Server en Conexion.cs y las rutas en Program.cs.

En Swagger, ejecuta POST /login y usa el token de la respuesta en Authorize. Luego abre el grupo Productos. Prueba GET para listar (200), POST para crear (201), GET por ID para consultar (200 o 404), PUT para actualizar (204) y DELETE para desactivar (204). Envía un producto sin nombre para comprobar el 400. Las mismas solicitudes están en RefugioApi.http.
