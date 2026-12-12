const campos = ['codigo', 'nombre', 'descripcion', 'tipoProducto', 'idCategoria',
    'idProveedor', 'precioVenta', 'stock', 'esSujetoImpuesto', 'tasaImpuesto'];
let urlPrevia = '';
let imagenGuardada = false;

function limpiarImagen() {
    imagenGuardada = false;
    mostrarImagen(null);
    $('descargarImagen').hidden = true;
}

function mostrarImagen(blob, mensaje = '') {
    if (urlPrevia) URL.revokeObjectURL(urlPrevia);
    urlPrevia = blob ? URL.createObjectURL(blob) : '';
    $('imagenPrevia').hidden = !urlPrevia;
    if (urlPrevia) $('imagenPrevia').src = urlPrevia;
    else $('imagenPrevia').removeAttribute('src');
    $('estadoImagen').textContent = mensaje;
    $('vistaImagen').hidden = !urlPrevia && !mensaje;
}

function llenarOpciones(id, lista) {
    $(id).replaceChildren(new Option('Seleccione', ''));
    lista.forEach(item => $(id).add(new Option(item.nombre, item.id)));
}

async function cargarPanel() {
    const [categorias, proveedores] = await Promise.all([
        peticion('/categorias'), peticion('/proveedores')
    ]);
    llenarOpciones('idCategoria', categorias);
    llenarOpciones('idProveedor', proveedores);
    await listar();
}

function nombreOpcion(id, valor) {
    return Array.from($(id).options).find(opcion => opcion.value === String(valor))?.text ?? valor;
}

async function listar() {
    const buscar = $('buscar').value.trim();
    const productos = await peticion('/productos?' + new URLSearchParams({ buscar }));
    const titulos = Array.from($('filas').closest('table').tHead.rows[0].cells, celda => celda.textContent.trim());
    const filas = productos.map(p => {
        const fila = document.createElement('tr');
        const valores = [p.codigo, p.nombre, p.tipoProducto,
            nombreOpcion('idCategoria', p.idCategoria), nombreOpcion('idProveedor', p.idProveedor),
            '$' + p.precioVenta.toFixed(2), p.stock];
        valores.forEach((valor, indice) => agregarCelda(fila, titulos[indice], valor));
        const acciones = agregarCelda(fila, titulos[valores.length], '');
        acciones.classList.add('acciones-fila');
        for (const [texto, accion] of [['Editar', editar], ['Desactivar', desactivar]]) {
            const boton = document.createElement('button');
            boton.type = 'button';
            boton.textContent = texto;
            boton.className = texto === 'Editar' ? 'secundario' : 'eliminar';
            boton.onclick = () => ejecutar(() => accion(p.idProducto));
            acciones.append(boton);
        }
        return fila;
    });
    $('filas').replaceChildren(...filas);
    $('cantidad').textContent = productos.length === 1 ? '1 producto' : productos.length + ' productos';
    return productos;
}

function limpiarFormulario() {
    $('producto').reset();
    $('idProducto').value = '';
    $('tituloFormulario').textContent = 'Datos del producto';
    limpiarImagen();
}

async function editar(id) {
    aviso('');
    const p = await peticion('/productos/' + id);
    limpiarFormulario();
    $('idProducto').value = id;
    $('tituloFormulario').textContent = 'Editar producto';
    for (const campo of campos) {
        if ($(campo).type === 'checkbox') $(campo).checked = p[campo];
        else $(campo).value = p[campo] ?? '';
    }
    $('panelFormulario').scrollIntoView({ block: 'nearest' });
    imagenGuardada = Boolean(p.rutaImagen);
    $('descargarImagen').hidden = !imagenGuardada;
    if (imagenGuardada) {
        try {
            mostrarImagen(await peticion('/productos/' + id + '/imagen', 'GET', undefined, 'blob'),
                'Imagen guardada.');
        } catch (error) {
            if (!token) throw error;
            console.error('No se pudo cargar la imagen guardada: ', error);
            mostrarImagen(null, error.message);
        }
    }
}

async function desactivar(id) {
    if (!confirm('¿Desactivar este producto? Se ocultará del listado.')) return;
    aviso('');
    await peticion('/productos/' + id, 'DELETE');
    if (Number($('idProducto').value) === id) limpiarFormulario();
    let productos;
    try {
        productos = await listar();
    } catch (error) {
        console.error('No se pudo actualizar el listado tras desactivar: ', error);
        aviso('Producto desactivado. No se pudo actualizar el listado. ' + error.message, true);
        return;
    }
    if (productos.some(p => p.idProducto === id))
        aviso('Producto desactivado, pero todavía aparece en el listado. Pulsa Buscar para actualizarlo.', true);
    else
        aviso('Producto desactivado y verificado: ya no aparece en el listado.');
}

function sinCaracteresDeControl(texto) {
    for (const caracter of texto) {
        const codigo = caracter.codePointAt(0);
        if (codigo < 32 || codigo === 127) return false;
    }
    return true;
}

function leerProducto() {
    const datos = Object.fromEntries(campos.map(campo => [campo, $(campo).value.trim()]));

    // Campos obligatorios.
    if (['codigo', 'nombre', 'tipoProducto', 'idCategoria', 'idProveedor'].some(campo => !datos[campo]))
        throw new Error('Completa el código, nombre, tipo, categoría y proveedor.');

    // Longitudes.
    if (datos.codigo.length > 20 || datos.nombre.length > 100 || datos.descripcion.length > 300)
        throw new Error('El código admite hasta 20 caracteres, el nombre hasta 100 y la descripción hasta 300.');
    if (!sinCaracteresDeControl(datos.codigo) || !sinCaracteresDeControl(datos.nombre))
        throw new Error('El código y el nombre no admiten caracteres de control.');

    // Tipo de producto.
    if (!['Libro', 'Papeleria'].includes(datos.tipoProducto))
        throw new Error('Selecciona el tipo de producto: Libro o Papelería.');

    // Precio: mayor que cero, hasta 99,999,999.99 y máximo dos decimales.
    const precio = Number(datos.precioVenta);
    if (!datos.precioVenta || !Number.isFinite(precio) || precio <= 0 || precio > 99999999.99 || Number(precio.toFixed(2)) !== precio)
        throw new Error('Ingresa un precio mayor que cero, hasta 99,999,999.99 y con máximo dos decimales.');

    // Existencias: entero entre 0 y 2,147,483,647.
    const stock = Number(datos.stock);
    if (!datos.stock || !Number.isInteger(stock) || stock < 0 || stock > 2147483647)
        throw new Error('Ingresa una cantidad entera entre 0 y 2,147,483,647.');

    // ITBMS: entre 0 y 100, máximo dos decimales; obligatoria solo si el producto está gravado.
    const gravado = $('esSujetoImpuesto').checked;
    const tasa = datos.tasaImpuesto === '' ? 0 : Number(datos.tasaImpuesto);
    if (!Number.isFinite(tasa) || tasa < 0 || tasa > 100 || Number(tasa.toFixed(2)) !== tasa)
        throw new Error('La tasa de ITBMS debe estar entre 0 y 100 y admitir máximo dos decimales.');
    if (gravado && tasa <= 0)
        throw new Error('Indica la tasa de ITBMS (mayor que cero) porque el producto está sujeto a impuesto.');
    if (!gravado && tasa !== 0)
        throw new Error('Deja la tasa de ITBMS en 0 o marca el producto como sujeto a impuesto.');

    return { ...datos, precioVenta: precio, stock, idCategoria: Number(datos.idCategoria),
        idProveedor: Number(datos.idProveedor), esSujetoImpuesto: gravado,
        tasaImpuesto: gravado ? tasa : 0 };
}

function validarArchivo(archivo) {
    if (!archivo) return;
    const extensionValida = /\.(jpe?g|png)$/i.test(archivo.name);
    const tipoValido = !archivo.type || ['image/jpeg', 'image/png'].includes(archivo.type);
    if (!extensionValida || !tipoValido || archivo.size === 0 || archivo.size > 5 * 1024 * 1024)
        throw new Error('Selecciona una imagen JPG o PNG de hasta 5 MB.');
}

async function guardarProducto() {
    aviso('');
    const idAnterior = Number($('idProducto').value);
    const archivo = $('archivoImagen').files[0];
    const datos = leerProducto();
    validarArchivo(archivo);
    const resultado = await peticion(idAnterior ? '/productos/' + idAnterior : '/productos',
        idAnterior ? 'PUT' : 'POST', datos);
    const id = idAnterior || resultado.idProducto;
    let mensaje = 'Producto guardado.';
    let error = false;
    if (archivo) {
        try {
            const formulario = new FormData();
            formulario.append('archivo', archivo);
            await peticion('/productos/' + id + '/imagen', 'POST', formulario);
        } catch (e) {
            console.error('No se pudo confirmar la carga de la imagen: ', e);
            mensaje += ' La imagen no se confirmó. Abre el producto para verificarla antes de volver a cargarla. ' + e.message;
            error = true;
        }
    }
    if (token) {
        limpiarFormulario();
        $('buscar').value = '';
        try {
            const productos = await listar();
            if (!productos.some(p => p.idProducto === id)) {
                mensaje += ' No se encontró en el listado actualizado.';
                error = true;
            }
        } catch (e) {
            console.error('No se pudo actualizar el listado tras guardar: ', e);
            mensaje += ' No se pudo actualizar el listado. ' + e.message;
            error = true;
        }
    }
    aviso(mensaje, error);
}

$('producto').onsubmit = e => {
    e.preventDefault();
    aviso('');
    if (!$('producto').reportValidity()) return;
    ejecutar(guardarProducto);
};
$('producto').addEventListener('invalid', () => aviso(''), true);
$('producto').oninput = () => aviso('');
$('formBuscar').onsubmit = e => {
    e.preventDefault();
    ejecutar(async () => {
        aviso('');
        if (!$('idCategoria').options[1] || !$('idProveedor').options[1]) await cargarPanel();
        else await listar();
    });
};
$('nuevo').onclick = () => {
    limpiarFormulario();
    $('panelFormulario').scrollIntoView({ block: 'nearest' });
    $('codigo').focus();
};
$('limpiar').onclick = limpiarFormulario;
$('archivoImagen').onchange = () => ejecutar(async () => {
    const archivo = $('archivoImagen').files[0];
    try {
        validarArchivo(archivo);
    } catch (error) {
        $('archivoImagen').value = '';
        mostrarImagen(null, error.message);
        throw error;
    }
    if (archivo) mostrarImagen(archivo, 'Imagen seleccionada.');
    else if (imagenGuardada) {
        const blob = await peticion('/productos/' + $('idProducto').value + '/imagen', 'GET', undefined, 'blob');
        mostrarImagen(blob, 'Imagen guardada.');
    } else mostrarImagen(null);
});
$('descargarImagen').onclick = () => ejecutar(async () => {
    const blob = await peticion('/productos/' + $('idProducto').value + '/imagen?descargar=true',
        'GET', undefined, 'blob');
    const enlace = document.createElement('a');
    enlace.href = URL.createObjectURL(blob);
    enlace.download = 'producto-' + $('idProducto').value + (blob.type === 'image/png' ? '.png' : '.jpg');
    enlace.click();
    setTimeout(() => URL.revokeObjectURL(enlace.href), 1000);
});

if (!token) location.replace(rutaInicio);
else ejecutar(async () => {
    await mostrarSesion();
    $('gestion').hidden = false;
    await cargarPanel();
});