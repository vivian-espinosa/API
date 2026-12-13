# Desarrollo de Software IV — Persona 1

Base: versión sincronizada del semestral de Software V (main, merge df19c4b). Se conservan SQL Server Express, script SQL, web y dependencias de la API. No ejecutar el script SQL si ya existe la base.

## Alcance y arquitectura

- WinForms sigue usando .NET Framework 4.7.2; API .NET 10. No se agregó ningún paquete NuGet a WinForms. Se utiliza HttpClient y el serializador JSON de System.Web.Extensions (referencia del framework).
- `ClienteApi.cs`: cliente HTTP compartido, URL en `App.config` (`https://localhost:7001/`), token Bearer, timeout de 26 s, manejo de respuestas HTTP. No se deshabilita validación TLS.
- `UsuarioBD.cs`, `frmLogin.cs`, `frmUsuarios.cs`: login, cierre de sesión, CRUD (desactivación lógica), validación, actualización del listado. La API conserva autenticación por hash y permisos por rol.
- `Sesion.cs`: token en memoria y rol. `frmPrincipal.cs` conserva la visibilidad original de los módulos administrativos; la API impide su consulta por un vendedor aun si se intenta llamar directamente.
- `BitacoraBD.cs`, `frmBitacora.cs`: consulta y filtros por HTTP. La API devuelve hasta 500 registros coincidentes, del más reciente al más antiguo; filtros de módulo y acción provienen de la API. El método estático SQL Registrar de BitacoraBD se mantiene temporalmente para los módulos de los otros integrantes.
- `Program.cs` de la API: registra login correcto, fallido y logout, y CRUD de Usuarios; distingue origen declarado `[WinForms]` o `[Web/API]` en esos eventos. Es una etiqueta informativa, no una identidad autenticada del cliente. La página web no se modificó. Los endpoints de los otros módulos siguen intactos.
- Usuarios: botón Exportar usuarios por rol. Genera CSV UTF-8 con separador punto y coma, con activos, inactivos y total por cada rol. No exporta contraseñas ni tokens. Se obtiene información actualizada de GET /usuarios.

## Ejecutar y probar

1. Abrir `RefugioDelLector_Integrado.sln` en Visual Studio. Restaurar NuGet y compilar solución. Instalar el SDK .NET 10 y targeting pack .NET Framework 4.7.2 si faltan. Usar la instancia SQL Express existente.
2. Iniciar API con perfil https. Si se necesita ejecutar fuera de Visual Studio: `cd RefugioApi` y `dotnet run --launch-profile https`. La URL debe ser https://localhost:7001. Si HTTPS no es de confianza, verificar el certificado de desarrollo de .NET con `dotnet dev-certs https --check --trust`; no omitir la validación TLS.
3. En otra instancia de Visual Studio, ejecutar el proyecto de escritorio `RefugiodelLector` manteniendo la API en ejecución (también se puede configurar inicio múltiple de los dos proyectos). Abrir web en https://localhost:7001/. Usar las cuentas de prueba existentes del SQL, no crear otra base.
4. Verificar los casos siguientes. Son resultados esperados, no pruebas ya ejecutadas en Windows.

| Caso | Resultado esperado |
|---|---|
| Login WinForms correcto | 200, menú y rol correctos |
| Contraseña incorrecta | 401, mensaje, no entra, evento Login fallido |
| Login con API detenida | Mensaje de conexión, botón vuelve a habilitarse |
| Administrador | Ve Usuarios y Bitácora |
| Vendedor | No ve Usuarios ni Bitácora; GET /usuarios y GET /bitacora con su token devuelven 403 |
| Sin token | GET /usuarios devuelve 401 |
| Crear usuario de prueba con nombre único y clave >= 8 | 201, aparece al recargar en ambos clientes |
| Duplicar nombre de usuario | 409, mensaje, no duplica |
| Editar nombre de usuario de prueba dejando clave vacía | 204, conserva contraseña original |
| Desactivar usuario de prueba | 204; queda inactivo; ya no inicia sesión |
| Intentar desactivar propia cuenta admin | Bloqueo en pantalla; si se llama API, 400 |
| ID negativo o distinto al cuerpo del PUT | 400, no modifica registros |
| ID inexistente | 404 |
| Bitácora | Abrir como admin, observar entradas de login/usuarios hechas desde WinForms y desde web; filtrar por fechas, módulo, usuario y acción |
| Exportar | Guardar CSV, abrir en Excel y comparar activos/inactivos/total con los usuarios actuales |
| Token expirado | API rechaza las peticiones protegidas; cerrar sesión y entrar nuevamente |

## Coordinación del equipo

Los integrantes 2, 3 y 4 deben utilizar ClienteApi.Peticion<T>(HttpMethod.Get/Post/Put/Delete, ruta, datos) con el token de Sesion, y retirar sus accesos directos a SQL y sus llamadas al registro SQL de BitacoraBD. No duplicar el registro de auditoría que ya realiza la API. Permanecen pendientes Categorías, Proveedores, Productos, Clientes y Ventas en escritorio; alertas, reposición, los otros reportes y las pruebas integradas. El proyecto completo no cumple todavía el requisito de que únicamente la API acceda al SQL mientras dichos módulos no estén migrados.

## GitHub

Aplicar el parche sobre la versión sincronizada, en una rama nueva. Comprobar cambios remotos antes de integrar. No reemplazar archivos de los compañeros. No subir .vs, bin, obj ni credenciales. El código se revisó estáticamente; falta compilar y ejecutar en Windows con SQL Server.

## Diagnóstico de conexión (revisión final)

- `ApiUrl` está incluido en App.config, y si la clave no está presente se usa `https://localhost:7001/`. Una configuración XML dañada o una URL no válida se informa explícitamente. Se conserva la cadena SQL Express para los módulos que todavía debe migrar el equipo.
- Iniciar primero `RefugioApi` con el perfil `https`, comprobar que `https://localhost:7001/` abre y después iniciar `RefugiodelLector`. La página web por sí sola no inicia la API.
- El cliente distingue el fallo de conexión de los errores HTTP devueltos por la API, y reconoce fallos de confianza TLS cuando el sistema los identifica. No deshabilita la comprobación de certificados ni modifica la seguridad de Windows.
- Un bloqueo de Smart App Control al ejecutar WinForms es independiente del login y puede persistir aunque la compilación sea correcta. No se incluye ningún ejecutable precompilado ni certificado. No se garantiza que la política local permita ejecutar un nuevo binario; probar en un entorno de desarrollo autorizado si persiste.
- Para comprobar el repositorio sin incorporar ediciones locales anteriores, clonar main en una carpeta nueva, crear una rama, comprobar y aplicar el parche de esta revisión. No usar reset --hard ni sobrescribir el trabajo de otros integrantes.
