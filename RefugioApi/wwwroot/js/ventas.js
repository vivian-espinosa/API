const modulo = 'ventas';
const columnas = document.querySelectorAll('[data-campo]');

async function actualizarTrasCambio(mensaje, verificacion = null) {
    let registros;
    try {
        registros = await cargarRegistros();
    } catch (error) {
        console.error('No se pudo actualizar el listado tras el cambio: ', error);
        aviso(mensaje + ' El listado no se pudo actualizar. ' + error.message, true);
        return;
    }
    if (!verificacion) { aviso(mensaje); return; }
    const guardada = registros.some(registro => registro.numeroFactura === verificacion.numeroFactura);
    if (guardada) aviso(mensaje + ' Verificada en el listado.');
    else aviso(mensaje + ' No aparece en el listado actualizado. Pulsa Actualizar para revisarla.', true);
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

const formularioVenta = $('formularioVenta');
const lineasVenta = $('lineasVenta');
let inventarioVenta = [];

$('nuevaVenta').onclick = () => {
    if (!formularioVenta.hidden) {
        $('clienteVenta').focus();
        return;
    }
    ejecutar(async () => {
        aviso('');
        const [clientes, productos] = await Promise.all([
            peticion('/clientes'), peticion('/productos')
        ]);
        inventarioVenta = productos.filter(producto => producto.stock > 0);
        if (!inventarioVenta.length) throw new Error('No hay productos con existencias para vender.');
        $('clienteVenta').replaceChildren(new Option('Consumidor final', ''));
        for (const cliente of clientes.filter(cliente => cliente.activo)) {
            $('clienteVenta').add(new Option(cliente.nombre, cliente.idCliente));
        }
        lineasVenta.replaceChildren();
        agregarLineaVenta();
        formularioVenta.hidden = false;
    });
};

function agregarLineaVenta() {
    if (lineasVenta.childElementCount >= 50) {
        aviso('La factura admite hasta 50 productos distintos.', true);
        return;
    }
    const linea = $('plantillaLinea').content.firstElementChild.cloneNode(true);
    const selector = linea.querySelector('select');
    const cantidad = linea.querySelector('[name="cantidad"]');
    selector.add(new Option('Selecciona un producto', ''));
    for (const producto of inventarioVenta) {
        selector.add(new Option(
            producto.codigo + ' · ' + producto.nombre + ' (' + producto.stock + ' disponibles)',
            producto.idProducto
        ));
    }
    selector.onchange = () => {
        const producto = inventarioVenta.find(item => item.idProducto === Number(selector.value));
        cantidad.max = producto?.stock ?? '';
    };
    linea.querySelector('button').onclick = () => {
        if (lineasVenta.childElementCount === 1) {
            aviso('La factura necesita al menos un producto.', true);
            return;
        }
        linea.remove();
    };
    lineasVenta.append(linea);
    return selector;
}

$('agregarLinea').onclick = () => agregarLineaVenta()?.focus();
$('cancelarVenta').onclick = () => {
    formularioVenta.hidden = true;
    lineasVenta.replaceChildren();
    aviso('');
    $('nuevaVenta').focus();
};

function leerDetalles() {
    const lineas = Array.from(lineasVenta.children);
    if (!lineas.length)
        throw new Error('La factura necesita al menos un producto.');
    const detalles = lineas.map(linea => ({
        idProducto: Number(linea.querySelector('select').value),
        cantidad: Number(linea.querySelector('[name="cantidad"]').value),
        descuento: Number(linea.querySelector('[name="descuento"]').value)
    }));
    if (detalles.some(linea => !linea.idProducto))
        throw new Error('Selecciona un producto en cada línea de la factura.');
    if (detalles.some(linea => !Number.isInteger(linea.cantidad) || linea.cantidad < 1))
        throw new Error('La cantidad de cada producto debe ser un entero mayor que cero.');
    if (detalles.some(linea => !Number.isFinite(linea.descuento) || linea.descuento < 0))
        throw new Error('El descuento de cada línea no puede ser negativo.');
    if (new Set(detalles.map(linea => linea.idProducto)).size !== detalles.length)
        throw new Error('Coloca la cantidad total de cada producto en una sola línea.');
    for (const linea of detalles) {
        const producto = inventarioVenta.find(item => item.idProducto === linea.idProducto);
        if (producto && linea.cantidad > producto.stock)
            throw new Error('Solo hay ' + producto.stock + ' unidades disponibles de ' + producto.nombre + '.');
    }
    return detalles;
}

formularioVenta.onsubmit = evento => {
    evento.preventDefault();
    aviso('');
    if (!formularioVenta.reportValidity()) return;
    ejecutar(async () => {
        const detalles = leerDetalles();
        const factura = await peticion('/ventas', 'POST', {
            idCliente: Number($('clienteVenta').value) || null,
            detalles
        });
        formularioVenta.hidden = true;
        lineasVenta.replaceChildren();
        await actualizarTrasCambio(
            'Factura ' + factura.numeroFactura + ' registrada. Total: $' + Number(factura.total).toFixed(2) + '.',
            { numeroFactura: factura.numeroFactura });
    });
};

formularioVenta.oninput = () => aviso('');
formularioVenta.addEventListener('invalid', () => aviso(''), true);
