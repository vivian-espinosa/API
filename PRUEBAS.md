# Pruebas de Refugio del Lector

## 1. Pruebas al agregar productos

| Código | Acción | Dato de prueba | Resultado esperado |
|---|---|---|---|
| A-01 | Guardar el formulario vacío | Todos los campos en blanco | Muestra un aviso indicando que se deben completar los campos obligatorios. No se guarda el producto. |
| A-02 | Dejar el código vacío | Código vacío y demás campos completos | Muestra el aviso de campos obligatorios. |
| A-03 | Ingresar un código demasiado largo | 21 caracteres | Muestra un aviso indicando que el máximo permitido es de 20 caracteres. |
| A-04 | Ingresar un nombre demasiado largo | 101 caracteres | Muestra un aviso indicando que el máximo es de 100 caracteres. |
| A-05 | Ingresar una descripción demasiado larga | 301 caracteres | Muestra un aviso indicando que el máximo es de 300 caracteres. |
| A-06 | No seleccionar el tipo de producto | Dejar la opción predeterminada | Muestra un aviso de campo obligatorio. |
| A-07 | No seleccionar categoría o proveedor | Dejar los selectores sin seleccionar | Muestra un aviso de campos obligatorios. |
| A-08 | Dejar el precio vacío | Precio sin ingresar | Muestra un aviso indicando que el precio debe ser mayor que cero. |
| A-09 | Ingresar un precio negativo | -5 | Muestra un aviso de precio inválido. |
| A-10 | Ingresar precio cero | 0 | Muestra un aviso de precio inválido. |
| A-11 | Ingresar más de dos decimales | 10.125 | Muestra un aviso indicando que solo se permiten dos decimales. |
| A-12 | Ingresar un precio mayor al permitido | 100000000 | Muestra un aviso de precio fuera del límite permitido. |
| A-13 | Dejar las existencias vacías | Stock sin ingresar | Muestra un aviso indicando que se debe ingresar una cantidad entera. |
| A-14 | Ingresar existencias negativas | -1 | Muestra un aviso de existencias inválidas. |
| A-15 | Ingresar existencias con decimales | 3.5 | Muestra un aviso indicando que la cantidad debe ser un número entero. |
| A-16 | Marcar el producto como sujeto a ITBMS sin indicar tasa | Tasa 0 | Muestra un aviso solicitando indicar la tasa del impuesto. |
| A-17 | Ingresar una tasa de ITBMS fuera del rango | 150 | Muestra un aviso indicando que la tasa debe estar entre 0 y 100. |
| A-18 | Ingresar una tasa con más de dos decimales | 7.777 | Muestra un aviso indicando que solo se permiten dos decimales. |
| A-19 | Desmarcar ITBMS y dejar una tasa de 7 | Casilla desmarcada | Muestra un aviso indicando que se debe dejar la tasa en 0 o marcar el producto. |
| A-20 | Desmarcar ITBMS y dejar la tasa en 0 | Casilla desmarcada, tasa 0 | El formulario permite guardar el producto. |
| A-21 | Seleccionar un archivo no permitido | Archivo GIF o PDF | Muestra un aviso indicando que solo se permiten imágenes JPG o PNG de hasta 5 MB. |
| A-22 | Seleccionar una imagen mayor al límite | JPG de 6 MB | Muestra un aviso indicando que el archivo supera el tamaño permitido. |
| A-23 | Guardar un producto correctamente | Datos completos y una imagen JPG de 1 MB | Muestra el mensaje "Producto guardado", limpia el formulario y el producto aparece en el listado. |

## 2. Pruebas al editar productos

| Código | Acción | Dato de prueba | Resultado esperado |
|---|---|---|---|
| E-01 | Editar un producto y dejar el código vacío | Borrar el código | Muestra un aviso de campo obligatorio y no modifica el producto. |
| E-02 | Editar el precio | Ingresar 0 | Muestra un aviso de precio inválido y no guarda los cambios. |
| E-03 | Editar las existencias | Ingresar -2 | Muestra un aviso de existencias inválidas. |
| E-04 | Modificar la tasa de ITBMS | Ingresar 101 | Muestra un aviso indicando que la tasa debe estar entre 0 y 100. |
| E-05 | Cambiar solamente el nombre | Modificar un campo y guardar | Muestra el mensaje "Producto guardado" y el listado presenta el nombre actualizado. |
| E-06 | Editar sin modificar los datos | Abrir el formulario y guardar | Guarda sin errores y no crea registros duplicados. |
| E-07 | Editar un producto que tiene imagen | Abrir la opción Editar | Muestra la vista previa y permite descargar la imagen guardada. |

## 3. Pruebas al eliminar productos

| Código | Acción | Resultado esperado |
|---|---|---|
| D-01 | Pulsar Desactivar y cancelar la confirmación | El producto permanece en el listado y no se realiza la eliminación. |
| D-02 | Pulsar Desactivar y aceptar la confirmación | Muestra el mensaje indicando que el producto fue desactivado y que ya no aparece en el listado. |
| D-03 | Buscar un producto después de desactivarlo | El producto ya no aparece en los resultados. |
| D-04 | Desactivar el producto que está abierto en el formulario | El formulario se limpia automáticamente. |
| D-05 | Desactivar un producto mientras hay un filtro de búsqueda activo | El listado se actualiza y el producto deja de aparecer. |
| D-06 | Desconectar la API después de realizar la eliminación | Muestra un aviso indicando que no se pudo actualizar el listado. |

## 4. Pruebas de validación en los demás módulos

Estas pruebas corresponden a los módulos de Categorías, Proveedores, Clientes y Usuarios.

| Código | Módulo | Acción | Resultado esperado | Ejecutado |
|---|---|---|---|---|
| V-01 | Categorías | Guardar el nombre utilizando solamente espacios | Muestra un aviso indicando que el nombre es obligatorio. | Sí |
| V-02 | Categorías | Ingresar un nombre de más de 50 caracteres | El campo no permite escribir más de 50 caracteres. | Sí |
| V-03 | Proveedores | Guardar un nombre utilizando solamente espacios | Muestra un aviso indicando que el nombre es obligatorio. | Sí |
| V-04 | Proveedores | Ingresar un correo con formato incorrecto | El navegador muestra un mensaje indicando que la dirección de correo no es válida. | Sí |
| V-05 | Clientes | Ingresar el nombre Juan123 Pérez | Muestra un aviso indicando que el nombre solo admite letras, espacios, guiones y apóstrofes. | Sí |
| V-06 | Clientes | Ingresar una cédula sin los tres grupos | Muestra un aviso indicando el formato correcto de la cédula. | Sí |
| V-07 | Clientes | Dejar la cédula vacía | El navegador indica que se debe completar el campo. | Sí |
| V-07b | Clientes | Corregir un campo que presenta un error | El aviso anterior desaparece al escribir nuevamente. | Sí |
| V-08 | Usuarios | Crear un usuario con una contraseña de 7 caracteres | Muestra un aviso indicando que la contraseña debe tener al menos 8 caracteres. | Sí |
| V-09 | Usuarios | Intentar desactivar la propia cuenta desde Editar | Muestra un aviso indicando que no se puede desactivar la propia cuenta. | Sí |
| V-10 | Usuarios | Intentar desactivar la propia cuenta desde el listado | Muestra el mismo aviso y no permite continuar con la acción. | Sí |
| V-11 | Todos | Dejar un campo obligatorio con espacios | El sistema rechaza el registro e indica que el campo es obligatorio. | Sí |

## 5. Pruebas de comprobación después de guardar, editar y eliminar

En estas pruebas se comprueba que los cambios realizados se reflejen correctamente en el listado de cada módulo.

| Código | Módulo | Operación | Resultado obtenido | Ejecutado |
|---|---|---|---|---|
| C-01 | Categorías | Crear un registro | El nuevo registro aparece en el listado y muestra el mensaje de confirmación. | Sí |
| C-02 | Categorías | Editar el nombre de una categoría | El listado muestra el nombre actualizado. | Sí |
| C-03 | Categorías | Eliminar una categoría | El registro desaparece del listado después de confirmar la eliminación. | Sí |
| C-04 | Clientes | Crear un cliente de prueba | El nuevo cliente aparece en el listado. | Sí |
| C-05 | Clientes | Eliminar el cliente de prueba | El registro queda inactivo y aparece con el estado Activo = No. | Sí |
| C-06 | Proveedores | Crear, editar y eliminar un proveedor | Las tres operaciones se realizan correctamente y el listado se actualiza después de cada una. | Sí |
| C-06b | Usuarios | Editar un usuario sin modificar sus datos | Se guardan los cambios sin alterar los cuatro usuarios existentes ni enviar la contraseña. | Sí |
| C-06c | Usuarios | Desactivar una cuenta existente | La cuenta queda inactiva y puede volver a activarse desde la opción Editar. | Sí, durante la demostración en vivo |
| C-07 | Todos | Intentar guardar cuando la API está desconectada | Muestra un aviso indicando que no se pudo actualizar el listado. | Sí |
| C-08 | Todos | Pulsar Guardar dos veces seguidas | El sistema evita que se envíen dos solicitudes para la misma operación. | Sí |

## 6. Pruebas de sesión y acceso al sistema

| Código | Acción | Resultado esperado |
|---|---|---|
| S-01 | Intentar ingresar directamente al módulo de Productos sin iniciar sesión | El sistema redirige al inicio y no permite acceder al módulo. |
| S-02 | Ingresar credenciales incorrectas | Muestra un aviso de error y mantiene bloqueado el acceso al panel. |
| S-03 | Intentar guardar cuando la sesión ha vencido | La API devuelve un error 401 y el sistema redirige al inicio. |
| S-04 | Pulsar rápidamente dos veces el botón Guardar | El sistema procesa una sola solicitud. |

## 7. Pruebas de responsividad

Se realizaron comprobaciones para verificar que el sitio se adapte a diferentes tamaños de pantalla.

| Código | Dispositivo o ancho | Resultado esperado |
|---|---|---|
| R-01 | PC de 1280 px o más | El contenido se muestra correctamente y no presenta desplazamiento horizontal. |
| R-02 | Tableta de aproximadamente 1024 px | El menú se adapta al tamaño de pantalla y el contenido se mantiene dentro del espacio disponible. |
| R-03 | Móvil de aproximadamente 375 px | El contenido se organiza en una columna, aparece el menú hamburguesa y los botones se pueden utilizar correctamente. |
| R-04 | Móvil con un mensaje de error largo | El mensaje se ajusta al espacio disponible sin afectar el diseño. |

### Resultados de la revisión del 08/12/2026

Se realizaron comprobaciones en diferentes tamaños de pantalla para verificar que las páginas no presentaran desplazamiento horizontal.

| Ancho de pantalla | Página | Desplazamiento horizontal | Menú |
|---|---|---|---|
| 1280 px | Productos | No presenta | Enlaces en línea |
| 1024 px | Productos | No presenta | Enlaces en línea |
| 768 px | Productos | No presenta | Enlaces en línea |
| 375 px | Productos | No presenta | Menú hamburguesa |

También se realizaron las siguientes comprobaciones en la versión móvil:

- El menú hamburguesa aparece correctamente y permite mostrar u ocultar los enlaces.
- Los enlaces del menú tienen una altura de 44 px para facilitar su selección.
- La tabla de Productos se adapta a la pantalla y muestra los registros en formato de fichas con sus respectivas etiquetas y valores.
- El botón Nuevo producto y el buscador ocupan el ancho disponible.
- Los mensajes de error se ajustan al tamaño de la pantalla.