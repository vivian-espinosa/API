const configuracion = ['idCliente', [
    ['nombre', 'Nombre', 100, true],
    ['cedula', 'Cédula', 20, true],
    ['telefono', 'Teléfono', 20],
    ['correo', 'Correo', 100, false, 'email'],
    ['activo', 'Activo', 0, false, 'checkbox']
]];

const modulo = 'clientes';
const columnas = document.querySelectorAll('[data-campo]');

const formulario = document.getElementById('formularioCrud');
let registroActual = null;

if (configuracion && formulario) {
    const [, campos] = configuracion;
    for (const [nombre, titulo, maximo, requerido, tipo = 'text'] of campos) {
        const etiqueta = document.createElement('label');
        const entrada = document.createElement(tipo === 'select' ? 'select' : 'input');
        etiqueta.textContent = titulo;
        etiqueta.htmlFor = 'crud-' + nombre;
        entrada.id = etiqueta.htmlFor;
        entrada.name = nombre;
        entrada.required = Boolean(requerido);
        if (tipo === 'select') {
            entrada.add(new Option('Vendedor'));
            entrada.add(new Option('Administrador'));
        } else {
            entrada.type = tipo;
            if (maximo) entrada.maxLength = maximo;
        }
        if (tipo === 'password') {
            entrada.minLength = 8;
            entrada.autocomplete = 'new-password';
        }
        const grupo = document.createElement('div');
        grupo.className = tipo === 'checkbox' ? 'campo-crud campo-check' : 'campo-crud';
        grupo.append(etiqueta, entrada);
        $('camposCrud').append(grupo);
    }
    $('nuevoRegistro').onclick = () => abrirFormulario();
    $('cancelarRegistro').onclick = () => { formulario.hidden = true; formulario.reset(); };
    formulario.onsubmit = evento => {
        evento.preventDefault();
        aviso('');
        if (!formulario.reportValidity()) return;
        ejecutar(async () => {
            const datos = leerRegistro();
            const editando = registroActual !== null;
            const idAnterior = registroActual;
            const respuesta = await peticion('/' + modulo + (editando ? '/' + idAnterior : ''), editando ? 'PUT' : 'POST', datos);
            formulario.hidden = true;
            formulario.reset();
            await actualizarTrasCambio('Registro guardado.',
                { id: respuesta?.[configuracion[0]] ?? idAnterior, accion: 'guardar' });
        });
    };
    formulario.oninput = () => aviso('');
    formulario.addEventListener('invalid', () => aviso(''), true);
}

function abrirFormulario(registro = null) {
    const [id, campos] = configuracion;
    registroActual = registro ? registro[id] : null;
    formulario.reset();
    $('tituloCrud').textContent = registro ? 'Editar registro' : 'Nuevo registro';
    for (const [nombre, , , , tipo] of campos) {
        const campo = formulario.elements.namedItem(nombre);
        if (tipo === 'checkbox') campo.checked = registro?.[nombre] ?? true;
        else if (tipo === 'password') campo.required = !registro;
        else if (registro) campo.value = registro[nombre] ?? '';
    }
    formulario.hidden = false;
    formulario.elements.namedItem(campos[0][0]).focus();
}

function sinCaracteresDeControl(texto) {
    for (const caracter of texto) {
        const codigo = caracter.codePointAt(0);
        if (codigo < 32 || codigo === 127) return false;
    }
    return true;
}

function validarCorreo(correo) {
    if (correo && !/^[^\s@]+@[^\s@]+$/.test(correo))
        throw new Error('El correo debe tener formato de correo, por ejemplo ana@refugio.com.');
}

function validarReglasEspecificas(datos) {
    if (!/^[\p{L} '-]+$/u.test(datos.nombre))
        throw new Error('El nombre del cliente solo admite letras, espacios, guiones y apóstrofes.');
    if (datos.cedula && !/^[\p{L}\p{N}]+-[\p{L}\p{N}]+-[\p{L}\p{N}]+$/u.test(datos.cedula))
        throw new Error('La cédula debe tener tres grupos separados por guiones, por ejemplo 100-1234-5678.');
    validarCorreo(datos.correo);
}

function leerRegistro() {
    const [, campos] = configuracion;
    const datos = {};
    for (const [nombre, titulo, maximo, requerido, tipo = 'text'] of campos) {
        const campo = formulario.elements.namedItem(nombre);
        if (tipo === 'checkbox') { datos[nombre] = campo.checked; continue; }
        // Al editar, la contraseña se deja sin enviar cuando está en blanco: no se cambia.
        if (tipo === 'password' && !campo.value) continue;
        const valor = campo.value.trim();
        datos[nombre] = valor;
        if (requerido && !valor)
            throw new Error('El campo "' + titulo + '" es obligatorio.');
        if (maximo && valor.length > maximo)
            throw new Error('El campo "' + titulo + '" admite hasta ' + maximo + ' caracteres.');
        if (!sinCaracteresDeControl(valor))
            throw new Error('El campo "' + titulo + '" no admite caracteres de control.');
    }
    validarReglasEspecificas(datos);
    return datos;
}

function comprobarCambio(registros, verificacion) {
    const clave = configuracion[0];
    const registro = registros.find(elemento => elemento[clave] === verificacion.id);
    const borradoLogico = modulo === 'clientes' || modulo === 'usuarios';
    if (verificacion.accion === 'eliminar') {
        if (!registro) return { mensaje: 'Verificado: ya no aparece en el listado.' };
        if (borradoLogico && registro.activo === false)
            return { mensaje: 'Verificado: quedó marcado como inactivo en el listado.' };
        return { mensaje: 'El listado no refleja la eliminación. Pulsa Actualizar antes de repetir.', error: true };
    }
    if (!registro)
        return { mensaje: 'No se encontró en el listado actualizado. Pulsa Actualizar para revisarlo.', error: true };
    return { mensaje: 'Verificado en el listado.' };
}

async function actualizarTrasCambio(mensaje, verificacion = null) {
    let registros;
    try {
        registros = await cargarRegistros();
    } catch (error) {
        console.error('No se pudo actualizar el listado tras el cambio: ', error);
        aviso(mensaje + ' El listado no se pudo actualizar. ' + error.message, true);
        return;
    }
    const comprobacion = verificacion && verificacion.id != null ? comprobarCambio(registros, verificacion) : null;
    if (!comprobacion) { aviso(mensaje); return; }
    aviso(mensaje + ' ' + comprobacion.mensaje, comprobacion.error === true);
}

function agregarAcciones(fila, registro) {
    const celda = agregarCelda(fila, 'Acciones', '');
    celda.classList.add('acciones-fila');
    const id = registro[configuracion[0]];
    const editar = document.createElement('button');
    editar.type = 'button'; editar.className = 'secundario';
    editar.textContent = 'Editar';
    editar.onclick = () => abrirFormulario(registro);
    const eliminar = document.createElement('button');
    eliminar.type = 'button'; eliminar.className = 'eliminar';
    eliminar.textContent = modulo === 'usuarios' ? 'Desactivar' : 'Eliminar';
    eliminar.onclick = () => {
        if (!confirm('¿Confirmas esta acción sobre el registro?')) return;
        ejecutar(async () => {
            await peticion('/' + modulo + '/' + id, 'DELETE');
            if (registroActual === id) { formulario.hidden = true; formulario.reset(); }
            await actualizarTrasCambio('Registro eliminado.',
                { id, accion: 'eliminar' });
        });
    };
    celda.append(editar, eliminar);
}

async function cargarRegistros() {
    aviso('');
    const registros = await peticion('/' + modulo);
    const filas = registros.map(registro => {
        const fila = document.createElement('tr');
        for (const campo of columnas) {
            const valor = registro[campo.dataset.campo];
            agregarCelda(fila, campo.textContent.trim(), typeof valor === 'boolean' ? (valor ? 'Sí' : 'No') : (valor ?? ''));
        }
        if (configuracion && formulario) agregarAcciones(fila, registro);
        return fila;
    });
    $('filas').replaceChildren(...filas);
    $('cantidad').textContent = filas.length === 1 ? '1 registro' : filas.length + ' registros';
    return registros;
}

$('actualizar').onclick = () => ejecutar(cargarRegistros);
if (!token) location.replace(rutaInicio);
else ejecutar(async () => {
    await mostrarSesion();
    await cargarRegistros();
    $('gestion').hidden = false;
});
