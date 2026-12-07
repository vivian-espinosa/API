// Persona 2: inicio/cierre de sesión y acceso al panel.
// Persona 3: implementar el consumo CRUD y la actualización del listado.
// Persona 4: implementar validaciones de formularios y pruebas integradas.
const API = '';
const $ = id => document.getElementById(id);
let token = '';
let rolActual = '';
function mostrarModulo(nombre) {
    if (!token || (['usuarios','bitacora'].includes(nombre) && rolActual !== 'Administrador')) return;
    document.querySelectorAll('[data-panel]').forEach(p => p.hidden = p.dataset.panel !== nombre);
    document.querySelectorAll('[data-modulo]').forEach(b => b.setAttribute('aria-pressed', String(b.dataset.modulo === nombre)));
}
document.querySelectorAll('[data-modulo]').forEach(b => b.addEventListener('click', () => mostrarModulo(b.dataset.modulo)));

let ocupado = false, versionSesion = 0;
function aviso(mensaje, error = false) {
    $('aviso').textContent = mensaje;
    $('aviso').classList.toggle('error', error);
    $('aviso').hidden = !mensaje;
}
function cerrarLocal() {
    versionSesion++; token = ''; rolActual = '';
    document.querySelectorAll('[data-admin]').forEach(b => b.hidden = true);
    document.querySelectorAll('[data-panel] form').forEach(f => f.reset());
    document.querySelectorAll('[data-panel] tbody').forEach(t => t.replaceChildren());
    $('gestion').hidden = true; $('acceso').hidden = false;
    $('salir').hidden = true; $('usuario').hidden = true; $('usuario').textContent = '';
    $('login').reset(); $('producto').reset(); $('formBuscar').reset();
    $('filas').replaceChildren(); $('cantidad').textContent = 'Listado pendiente de integración.';
    $('idProducto').value = ''; $('tituloFormulario').textContent = 'Registrar producto';
    $('guardar').textContent = 'Guardar';
    $('vistaImagen').hidden = true; $('imagenPrevia').removeAttribute('src');
    $('descargarImagen').hidden = true;
}
// Un límite cubre tanto la conexión como la lectura del cuerpo de la respuesta.
async function peticion(ruta, metodo = 'GET', datos, tipo = 'json') {
    const headers = {}, controlador = new AbortController(), sesion = versionSesion;
    if (token) headers.Authorization = 'Bearer ' + token;
    const formulario = datos instanceof FormData;
    if (datos !== undefined && !formulario) headers['Content-Type'] = 'application/json';
    const temporizador = setTimeout(() => controlador.abort(), 26000);
    try {
        let respuesta;
        try {
            respuesta = await fetch(API + ruta, { method: metodo, headers,
                body: datos === undefined ? undefined : formulario ? datos : JSON.stringify(datos),
                cache: 'no-store', signal: controlador.signal });
        } catch (e) {
            throw new Error(controlador.signal.aborted ? 'La API tardó demasiado. Revisa el listado antes de repetir una modificación.' : 'No se pudo conectar con la API. Comprueba que esté ejecutándose.');
        }
        if (sesion !== versionSesion) throw new Error('La sesión cambió. Inicia sesión nuevamente.');
        if (respuesta.status === 204) return;
        if (respuesta.ok && tipo === 'blob') return await respuesta.blob();
        const texto = await respuesta.text(); let resultado;
        try { resultado = JSON.parse(texto); } catch { resultado = null; }
        if (!respuesta.ok) {
            if (respuesta.status === 401 && ruta !== '/login') cerrarLocal();
            throw new Error(resultado?.mensaje || ({400:'Revisa los datos enviados.',401:'Credenciales inválidas o sesión vencida.',403:'No tiene permiso.',404:'Registro no encontrado.',409:'Conflicto o código duplicado.',413:'Archivo demasiado grande.',415:'Formato no admitido.',429:'Demasiados intentos. Espera un minuto.',503:'SQL Server no está disponible.',504:'Se agotó el tiempo de espera. Revisa antes de repetir.'}[respuesta.status] || 'Error HTTP ' + respuesta.status));
        }
        if (resultado === null) throw new Error('La API devolvió una respuesta inesperada.');
        return resultado;
    } catch (e) {
        if (controlador.signal.aborted) throw new Error('La solicitud excedió el tiempo límite. Revisa el listado antes de repetir una modificación.');
        throw e;
    } finally { clearTimeout(temporizador); }
}
// Evita dobles clics, cambios simultáneos y formularios bloqueados por errores.
async function ejecutar(accion) {
    if (ocupado) return;
    ocupado = true;
    const controles = Array.from(document.querySelectorAll('button, input, select, textarea'));
    const previos = controles.map(x => x.disabled);
    controles.forEach(x => x.disabled = true); $('cargando').hidden = false;
    try { await accion(); }
    catch (e) { aviso(e.message || 'No se pudo completar la operación.', true); }
    finally {
        controles.forEach((x,i) => x.disabled = previos[i]);
        $('cargando').hidden = true; ocupado = false;
    }
}

// Solo autenticación: no se consultan productos, categorías ni proveedores desde aquí.
$('login').addEventListener('submit', e => {
    e.preventDefault();
    ejecutar(async () => {
        aviso('');
        try {
            const r = await peticion('/login', 'POST', {
                nombreUsuario: $('nombreUsuario').value.trim(),
                contrasena: $('contrasena').value
            });
            if (typeof r.token !== 'string' || !r.token || !r.usuario)
                throw new Error('Respuesta de inicio de sesión inválida.');
            token = r.token; rolActual = r.usuario.rol; $('contrasena').value = '';
            document.querySelectorAll('[data-admin]').forEach(b => b.hidden = rolActual !== 'Administrador');
            mostrarModulo('productos');
            $('usuario').textContent = r.usuario.nombreCompleto + ' | ' + r.usuario.rol;
            $('usuario').hidden = false; $('salir').hidden = false;
            $('acceso').hidden = true; $('gestion').hidden = false;
        } catch (e) { cerrarLocal(); throw e; }
    });
});
$('salir').onclick = () => ejecutar(async () => {
    try { await peticion('/logout', 'POST'); cerrarLocal(); aviso('Sesión cerrada.'); }
    catch (e) { cerrarLocal(); aviso('Sesión cerrada en el navegador. ' + e.message, true); }
});
// Las estructuras HTML del CRUD se entregan sin lógica de consumo.
// El atributo inert evita que se envíen formularios todavía no integrados.
