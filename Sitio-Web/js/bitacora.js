const modulo = 'bitacora';
const columnas = document.querySelectorAll('[data-campo]');

async function cargarRegistros() {
    aviso('');
    const registros = await peticion('/' + modulo);
    const filas = registros.map(registro => {
        const fila = document.createElement('tr');
        for (const campo of columnas) {
            const valor = registro[campo.dataset.campo];
            agregarCelda(fila, campo.textContent.trim(), typeof valor === 'boolean' ? (valor ? 'Sí' : 'No') : (valor ?? ''));
        }
        return fila;
    });
    $('filas').replaceChildren(...filas);
    $('cantidad').textContent = filas.length === 1 ? '1 registro' : filas.length + ' registros';
}

$('actualizar').onclick = () => ejecutar(cargarRegistros);
if (!token) location.replace(rutaInicio);
else ejecutar(async () => {
    await mostrarSesion();
    await cargarRegistros();
    $('gestion').hidden = false;
});
