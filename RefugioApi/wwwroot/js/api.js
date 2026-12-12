const menuMovil = document.querySelector('.menu-lateral');
if (menuMovil) {
    const botonMenu = document.createElement('button');
    const enlacesMenu = document.createElement('div');
    botonMenu.type = 'button';
    botonMenu.className = 'boton-menu-movil';
    botonMenu.setAttribute('aria-label', 'Abrir o cerrar el menú');
    botonMenu.setAttribute('aria-expanded', 'false');
    botonMenu.setAttribute('aria-controls', 'enlaces-menu');
    enlacesMenu.id = 'enlaces-menu';
    enlacesMenu.className = 'enlaces-menu';
    enlacesMenu.append(...menuMovil.children);
    menuMovil.append(botonMenu, enlacesMenu);

    function abrirMenuMovil(abierto) {
        botonMenu.setAttribute('aria-expanded', String(abierto));
        menuMovil.classList.toggle('menu-abierto', abierto);
    }

    botonMenu.addEventListener('click', () => abrirMenuMovil(!menuMovil.classList.contains('menu-abierto')));
    menuMovil.addEventListener('keydown', evento => {
        if (evento.key === 'Escape' && menuMovil.classList.contains('menu-abierto')) {
            abrirMenuMovil(false);
            botonMenu.focus();
        }
    });
}

const esLiveServer = ['localhost', '127.0.0.1'].includes(location.hostname) && location.port === '5500';
const API = esLiveServer ? 'http://localhost:5001' : '';
const rutaInicio = document.body.dataset.inicio;
const $ = id => document.getElementById(id);
let token = sessionStorage.getItem('refugio.token') || '';
let ocupado = false, versionSesion = 0;
function aviso(mensaje, error = false) {
    $('aviso').textContent = mensaje;
    $('aviso').classList.toggle('error', error);
    $('aviso').hidden = !mensaje;
}
function cerrarLocal() {
    versionSesion++;
    token = '';
    sessionStorage.removeItem('refugio.token');
    location.replace(rutaInicio);
}

async function mostrarSesion() {
    const usuario = await peticion('/sesion');
    $('usuario').textContent = usuario.nombreCompleto + ' | ' + usuario.rol;
    $('usuario').hidden = false;
    $('salir').hidden = false;
    const menu = document.querySelector('.menu-lateral');
    if (menu) {
        menu.querySelectorAll('[data-admin]').forEach(enlace => {
            enlace.hidden = usuario.rol !== 'Administrador';
        });
        menu.hidden = false;
        document.body.classList.add('escritorio');
    }
    return usuario;
}

$('salir').onclick = () => ejecutar(async () => {
    try { await peticion('/logout', 'POST'); }
    finally { cerrarLocal(); }
});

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


function agregarCelda(fila, titulo, valor) {
    const celda = fila.insertCell();
    const etiqueta = document.createElement('span');
    etiqueta.className = 'etiqueta-celda';
    etiqueta.setAttribute('aria-hidden', 'true');
    etiqueta.textContent = titulo;
    const contenido = document.createElement('div');
    contenido.className = 'valor-celda';
    contenido.textContent = valor;
    celda.append(etiqueta, contenido);
    return contenido;
}