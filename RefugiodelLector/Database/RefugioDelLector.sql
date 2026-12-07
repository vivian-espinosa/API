/* Claves de prueba:
         admin  / Admin123*   (Administrador)
         mperez / Vende123*   (Vendedor)
         jlopez / Vende123*   (Vendedor)
         mgomez / Vende123*   (Vendedor)
*/

-- 1. CREACION DE LA BASE DE DATOS
IF DB_ID('RefugioDelLector') IS NULL
BEGIN
    CREATE DATABASE RefugioDelLector;
END
GO

USE RefugioDelLector;
GO

-- 2. ELIMINACION DE OBJETOS PREVIOS (Evita errores al recrear)
IF OBJECT_ID('DetalleFactura', 'U') IS NOT NULL DROP TABLE DetalleFactura;
IF OBJECT_ID('Facturas',      'U') IS NOT NULL DROP TABLE Facturas;
IF OBJECT_ID('Bitacora',      'U') IS NOT NULL DROP TABLE Bitacora;
IF OBJECT_ID('Usuarios',      'U') IS NOT NULL DROP TABLE Usuarios;
IF OBJECT_ID('Productos',     'U') IS NOT NULL DROP TABLE Productos;
IF OBJECT_ID('Categorias',    'U') IS NOT NULL DROP TABLE Categorias;
IF OBJECT_ID('Proveedores',   'U') IS NOT NULL DROP TABLE Proveedores;
IF OBJECT_ID('Clientes',      'U') IS NOT NULL DROP TABLE Clientes;
GO

-- 3. TABLAS
-- 3.1 Categorias: clasificacion de los productos (novelas, cuadernos...)
CREATE TABLE Categorias
(
    IdCategoria  INT IDENTITY(1,1) NOT NULL,
    Nombre       VARCHAR(50)       NOT NULL,
    Descripcion  VARCHAR(200)      NULL,
    CONSTRAINT PK_Categorias PRIMARY KEY (IdCategoria),
    CONSTRAINT UQ_Categorias_Nombre UNIQUE (Nombre)
);
GO

-- 3.2 Proveedores: empresas/personas que suministran productos
CREATE TABLE Proveedores
(
    IdProveedor  INT IDENTITY(1,1) NOT NULL,
    Nombre       VARCHAR(100)      NOT NULL,
    Telefono     VARCHAR(20)       NULL,
    Correo       VARCHAR(100)      NULL,
    Direccion    VARCHAR(150)      NULL,
    CONSTRAINT PK_Proveedores PRIMARY KEY (IdProveedor)
);
GO

--  3.3 Productos: Libros y papelería unificados con control de ITBMS y borrado lógico (Activo=0).
CREATE TABLE Productos
(
    IdProducto          INT IDENTITY(1,1) NOT NULL,
    Codigo              VARCHAR(20)       NOT NULL,
    Nombre              VARCHAR(100)      NOT NULL,
    Descripcion         VARCHAR(300)      NULL,
    TipoProducto        VARCHAR(20)       NOT NULL,
    PrecioVenta         DECIMAL(10,2)     NOT NULL,
    Stock               INT               NOT NULL,
    IdCategoria         INT               NOT NULL,
    IdProveedor         INT               NOT NULL,
    EsSujetoImpuesto    BIT               NOT NULL,
    TasaImpuesto        DECIMAL(5,2)      NOT NULL,
    Activo              BIT               NOT NULL CONSTRAINT DF_Productos_Activo DEFAULT 1,
    RutaImagen          VARCHAR(500)      NULL,
    CONSTRAINT PK_Productos PRIMARY KEY (IdProducto),
    CONSTRAINT UQ_Productos_Codigo UNIQUE (Codigo),
    CONSTRAINT CK_Productos_Tipo CHECK (TipoProducto IN ('Libro', 'Papeleria')),
    CONSTRAINT CK_Productos_Precio CHECK (PrecioVenta > 0),
    CONSTRAINT CK_Productos_Stock CHECK (Stock >= 0),
    CONSTRAINT CK_Productos_Tasa CHECK (TasaImpuesto >= 0 AND TasaImpuesto <= 100),
    CONSTRAINT CK_Productos_ITBMS CHECK ((EsSujetoImpuesto = 1 AND TasaImpuesto > 0) OR (EsSujetoImpuesto = 0 AND TasaImpuesto = 0)),
    CONSTRAINT FK_Productos_Categorias FOREIGN KEY (IdCategoria) REFERENCES Categorias (IdCategoria),
    CONSTRAINT FK_Productos_Proveedores FOREIGN KEY (IdProveedor) REFERENCES Proveedores (IdProveedor)
);
GO

-- 3.4 Clientes: Compradores con cédula única y validaciones de formato. Borrado lógico con Activo=0.
CREATE TABLE Clientes
(
    IdCliente  INT IDENTITY(1,1) NOT NULL,
    Nombre     VARCHAR(100)      NOT NULL,
    Cedula     VARCHAR(20)       NOT NULL,
    Telefono   VARCHAR(20)       NULL,
    Correo     VARCHAR(100)      NULL,
    Activo     BIT               NOT NULL CONSTRAINT DF_Clientes_Activo DEFAULT 1,
    CONSTRAINT PK_Clientes PRIMARY KEY (IdCliente),
    CONSTRAINT UQ_Clientes_Cedula UNIQUE (Cedula),
    
    -- Restricción para evitar números y símbolos extraños en el nombre
    CONSTRAINT CK_Clientes_Nombre_Formato 
        CHECK (Nombre NOT LIKE '%[0-9!@#$%^&*()+=/\\{}|<>?:;]%'),
        
    -- Restricción para asegurar una estructura básica de cédula panameña
    CONSTRAINT CK_Clientes_FormatoCedula 
        CHECK (Cedula LIKE '%-%-%' AND LEN(Cedula) >= 5 AND LEN(Cedula) <= 20)
);
GO

-- 3.5 Usuarios: Personal autorizado. Credenciales cifradas con PBKDF2.
CREATE TABLE Usuarios
(
    IdUsuario       INT IDENTITY(1,1) NOT NULL,
    NombreCompleto  VARCHAR(100)      NOT NULL,
    NombreUsuario   VARCHAR(50)       NOT NULL,
    ContrasenaHash  VARBINARY(32)     NOT NULL,
    Sal             VARBINARY(16)     NOT NULL,
    Iteraciones     INT               NOT NULL,
    Rol             VARCHAR(20)       NOT NULL,
    Activo          BIT               NOT NULL CONSTRAINT DF_Usuarios_Activo DEFAULT 1,
    FechaCreacion   DATETIME2         NOT NULL CONSTRAINT DF_Usuarios_FechaCreacion DEFAULT GETDATE(),
    CONSTRAINT PK_Usuarios PRIMARY KEY (IdUsuario),
    CONSTRAINT UQ_Usuarios_NombreUsuario UNIQUE (NombreUsuario),
    CONSTRAINT CK_Usuarios_Rol
        CHECK (Rol IN ('Administrador','Vendedor')),
    CONSTRAINT CK_Usuarios_Activo
        CHECK (Activo IN (0,1)),
    CONSTRAINT CK_Usuarios_Iteraciones
        CHECK (Iteraciones > 0)
);
GO

-- 3.6 Facturas: Cabecera de ventas (IdCliente NULL = venta ocasional). Sin borrado físico.
CREATE TABLE Facturas
(
    IdFactura      INT IDENTITY(1,1) NOT NULL,
    NumeroFactura  VARCHAR(15)       NOT NULL,
    Fecha          DATETIME2         NOT NULL CONSTRAINT DF_Facturas_Fecha DEFAULT GETDATE(),
    IdCliente      INT               NULL,
    IdUsuario      INT               NOT NULL,
    Subtotal       DECIMAL(10,2)     NOT NULL,
    ImpuestoTotal  DECIMAL(10,2)     NOT NULL,
    Total          DECIMAL(10,2)     NOT NULL,
    CONSTRAINT PK_Facturas PRIMARY KEY (IdFactura),
    CONSTRAINT UQ_Facturas_Numero UNIQUE (NumeroFactura),
    CONSTRAINT CK_Facturas_Subtotal  CHECK (Subtotal >= 0),
    CONSTRAINT CK_Facturas_Impuesto  CHECK (ImpuestoTotal >= 0),
    CONSTRAINT CK_Facturas_Total     CHECK (Total >= 0),
    -- Total debe ser la suma de sus partes (consistencia cabecera/detalle)
    CONSTRAINT CK_Facturas_Suma
        CHECK (Total = Subtotal + ImpuestoTotal),
    CONSTRAINT FK_Facturas_Clientes
        FOREIGN KEY (IdCliente) REFERENCES Clientes (IdCliente),
    CONSTRAINT FK_Facturas_Usuarios
        FOREIGN KEY (IdUsuario) REFERENCES Usuarios (IdUsuario)
);
GO

-- 3.7 DetalleFactura: Histórico de renglones vendidos con precios e impuestos congelados.
CREATE TABLE DetalleFactura
(
    IdDetalle            INT IDENTITY(1,1) NOT NULL,
    IdFactura            INT               NOT NULL,
    IdProducto           INT               NOT NULL,
    Cantidad             INT               NOT NULL,
    PrecioUnitario       DECIMAL(10,2)     NOT NULL,
    Descuento            DECIMAL(10,2)     NOT NULL CONSTRAINT DF_Detalle_Descuento DEFAULT 0,
    TasaImpuestoAplicada DECIMAL(5,2)      NOT NULL,
    ImpuestoLinea        DECIMAL(10,2)     NOT NULL,
    CONSTRAINT PK_DetalleFactura PRIMARY KEY (IdDetalle),
    CONSTRAINT CK_Detalle_Cantidad   CHECK (Cantidad > 0),
    CONSTRAINT CK_Detalle_Precio     CHECK (PrecioUnitario > 0),
    CONSTRAINT CK_Detalle_Descuento  CHECK (Descuento >= 0),
    CONSTRAINT CK_Detalle_DescMax
        CHECK (Descuento <= Cantidad * PrecioUnitario),
    CONSTRAINT CK_Detalle_Tasa       CHECK (TasaImpuestoAplicada >= 0
                                          AND TasaImpuestoAplicada <= 100),
    CONSTRAINT CK_Detalle_Impuesto   CHECK (ImpuestoLinea >= 0),
    /*   Una factura registrada no se puede eliminar, por lo
       tanto tampoco se eliminan sus detalles (proteccion del historial).
    */
    CONSTRAINT FK_Detalle_Facturas
        FOREIGN KEY (IdFactura) REFERENCES Facturas (IdFactura),
    CONSTRAINT FK_Detalle_Productos
        FOREIGN KEY (IdProducto) REFERENCES Productos (IdProducto)
);
GO

-- 3.8 Bitacora: Auditoría de eventos del sistema. Solo inserción.
CREATE TABLE Bitacora
(
    IdBitacora   INT IDENTITY(1,1) NOT NULL,
    Fecha        DATETIME2         NOT NULL CONSTRAINT DF_Bitacora_Fecha DEFAULT GETDATE(),
    IdUsuario    INT               NULL,
    Modulo       VARCHAR(50)       NOT NULL,
    Accion       VARCHAR(50)       NOT NULL,
    Descripcion  VARCHAR(255)      NOT NULL,
    CONSTRAINT PK_Bitacora PRIMARY KEY (IdBitacora),
    /*   No se borran usuarios; el NULL es para acciones
       que ocurren sin usuario autenticado.
    */
    CONSTRAINT FK_Bitacora_Usuarios
        FOREIGN KEY (IdUsuario) REFERENCES Usuarios (IdUsuario)
);
GO

--   4. DATOS DE PRUEBA
-- 4.1 Categorias (6)
INSERT INTO Categorias (Nombre, Descripcion) VALUES
('Novelas',        'Ficcion y literatura narrativa'),
('Libros de texto','Libros academicos y universitarios'),
('Libros de aula', 'Material educativo escolar'),
('Cuadernos',      'Cuadernos, libretas y block de notas'),
('Escritura',      'Lapices, bolis y marcadores'),
('Art. de oficina','Carpetas, gomas y articulos varios');
GO

-- 4.2 Proveedores (4)
INSERT INTO Proveedores (Nombre, Telefono, Correo, Direccion) VALUES
('Distribuidora Libros Panama S.A.', '300-1122', 'ventas@distlibros.pa',   'Via Espana, Panama'),
('Editorial Nacional',               '300-3344', 'pedidos@ednacional.pa',  'Colon, Panama'),
('Papeleria Central Mayorista',      '300-5566', 'contacto@papcentral.pa', 'David, Chiriqui'),
('Libreria Universitaria',           '300-7788', 'info@libruniv.pa',       'San Miguelito, Panama');
GO

-- 4.3 Productos de prueba (15 registros con precios y stock iniciales).
INSERT INTO Productos
(Codigo, Nombre, Descripcion, TipoProducto, PrecioVenta, Stock,
 IdCategoria, IdProveedor, EsSujetoImpuesto, TasaImpuesto, RutaImagen) VALUES
('LIB-001', 'Cien anos de soledad',        'Novela, edicion rústica',        'Libro',    12.50, 18, 1, 1, 1, 7.00, 'Imagenes\LIB-001.png'),
('LIB-002', 'Calculo diferencial Vol. 1',  'Libro de texto universitario',   'Libro',    35.00, 10, 2, 4, 0, 0.00, 'Imagenes\LIB-002.png'),
('LIB-003', 'Matematicas 5to grado',       'Libro de aula escolar',          'Libro',    45.00, 12, 3, 2, 0, 0.00, 'Imagenes\LIB-003.png'),
('PAP-001', 'Cuaderno espiral 100 hojas',  'Cuaderno cuadriculado',          'Papeleria', 4.75, 60, 4, 3, 1, 7.00, 'Imagenes\PAP-001.png'),
('PAP-002', 'Boli azul punta fina',        'Boligrafo de tinta azul',        'Papeleria', 1.25, 150, 5, 3, 1, 7.00, 'Imagenes\PAP-002.png'),
('PAP-003', 'Lapiz No. 2',                 'Lapiz de grafito con goma',      'Papeleria', 0.50, 200, 5, 3, 1, 7.00, 'Imagenes\PAP-003.png'),
('PAP-004', 'Marcador permanente negro',   'Marcador punta chata',           'Papeleria', 3.25, 40, 5, 3, 1, 7.00, 'Imagenes\PAP-004.png'),
('PAP-005', 'Carpeta con broches',         'Carpeta de 3 anillas',           'Papeleria', 2.75, 35, 6, 3, 1, 7.00, 'Imagenes\PAP-005.png'),
('LIB-004', 'El tunel',                    'Novela de suspense',             'Libro',    18.99, 9,  1, 1, 1, 7.00, 'Imagenes\LIB-004.png'),
('LIB-005', 'Atlas escolar de Panama',     'Libro de consulta educativa',    'Libro',    22.00, 7,  3, 2, 0, 0.00, 'Imagenes\LIB-005.png'),
('PAP-006', 'Goma de borrar blanca',       'Articulo de oficina',            'Papeleria', 0.80, 90, 6, 3, 1, 7.00, 'Imagenes\PAP-006.png'),
('LIB-006', 'Poesia reunida',              'Antologia poetica',              'Libro',    15.00, 6,  1, 1, 1, 7.00, 'Imagenes\LIB-006.png'),
('PAP-007', 'Resaltador amarillo',         'Resaltador fosforescente',       'Papeleria', 2.10, 45, 5, 3, 1, 7.00, 'Imagenes\PAP-007.png'),
('LIB-007', 'Introduccion a la programacion', 'Libro de texto universitario','Libro',    42.00, 8,  2, 4, 0, 0.00, 'Imagenes\LIB-007.png'),
('PAP-008', 'Clips metálicos caja 100',    'Articulo de oficina',            'Papeleria', 1.60, 70, 6, 3, 1, 7.00, 'Imagenes\PAP-008.png');
GO

-- 4.4 Clientes (6)
INSERT INTO Clientes (Nombre, Cedula, Telefono, Correo) VALUES
('Maria Fernanda Castillo', '8-712-1345', '6611-2233', 'mfcastillo@gmail.com'),
('Carlos Andres Rodriguez', '4-890-4455', '6622-3344', NULL),
('Lucia Elena Batista',     '3-115-9988', '6633-4455', 'lucia.batista@hotmail.com'),
('Roberto Junior Diaz',     '9-456-7788', '6644-5565', NULL),
('Ana Sofia Guerra',        '1-556-3321', '6655-6677', 'anasguerra@gmail.com'),
('Diego Alonso Nieto',      '7-223-9012', '6666-7788', 'dnieto@outlook.com');
GO

-- 4.5 Usuarios con hashes PBKDF2 precalculados (admin y vendedores).
INSERT INTO Usuarios
(NombreCompleto, NombreUsuario, ContrasenaHash, Sal, Iteraciones, Rol, Activo, FechaCreacion) VALUES
('Administrador General', 'admin',
 0x6EC0D6D4CEA24B0E87B8AF94D714DD16298A1EC859757CF2A4778C7F3CF3F2AC,
 0xA1B2C3D4E5F60718293A4B5C6D7E8F90, 100000, 'Administrador', 1, '2026-10-01'),
('Maria Perez', 'mperez',
 0x023CD390B9A8F5E66E36983875A01B023B755AAB53A62723ED3244E600770936,
 0x11223344556677889900AABBCCDDEEFF, 100000, 'Vendedor', 1, '2026-10-01'),
('Jose Lopez', 'jlopez',
 0x7EDFA625456748CA8A5B3A1F28EBCC6992C900B0BDA8A142C9D68B68DDD84630,
 0x0F1E2D3C4B5A69788796A5B4C3D2E1F0, 100000, 'Vendedor', 1, '2026-10-05'),
('Maria Gomez', 'mgomez',
 0xE9B6C144CCF3F284CF117AB6EA3F77B79E330A03DF0809504011A51970F23555,
 0xDEADBEEFCAFEBABE0123456789ABCDEF, 100000, 'Vendedor', 1, '2026-10-12');
GO

-- 4.6 Facturas de ejemplo (cabecera).
INSERT INTO Facturas
(NumeroFactura, Fecha, IdCliente, IdUsuario, Subtotal, ImpuestoTotal, Total) VALUES
('FAC-000001', '2026-10-20 09:15:00', 1, 2,  39.25, 2.75, 42.00),
('FAC-000002', '2026-10-22 11:40:00', 2, 2,  41.25, 0.44, 41.69),
('FAC-000003', '2026-10-25 16:05:00', NULL, 3, 11.50, 0.81, 12.31),
('FAC-000004', '2026-10-28 10:30:00', 3, 4, 109.50, 1.37, 110.87),
('FAC-000005', '2026-11-01 15:20:00', 4, 2,  33.99, 2.38, 36.37),
('FAC-000006', '2026-11-02 12:10:00', 5, 3,  26.80, 0.34, 27.14);
GO

-- 4.7 Detalle de facturas (renglones con histórico).
INSERT INTO DetalleFactura
(IdFactura, IdProducto, Cantidad, PrecioUnitario, Descuento,
 TasaImpuestoAplicada, ImpuestoLinea) VALUES
(1, 1,  2, 12.50, 0.00,  7.00,  1.75),
(1, 4,  3,  4.75, 0.00,  7.00,  1.00),
(2, 2,  1, 35.00, 0.00,  0.00,  0.00),
(2, 5,  5,  1.25, 0.00,  7.00,  0.44),
(3, 6, 10,  0.50, 0.00,  7.00,  0.35),
(3, 7,  2,  3.25, 0.00,  7.00,  0.46),
(4, 3,  2, 45.00, 0.00,  0.00,  0.00),
(4, 8,  4,  2.75, 0.00,  7.00,  0.77),
(4, 4,  2,  4.75, 1.00,  7.00,  0.60),
(5, 9,  1, 18.99, 0.00,  7.00,  1.33),
(5, 5, 12,  1.25, 0.00,  7.00,  1.05),
(6, 10, 1, 22.00, 0.00,  0.00,  0.00),
(6, 11, 6,  0.80, 0.00,  7.00,  0.34);
GO

-- 4.8 Bitacora (10 acciones de ejemplo)
INSERT INTO Bitacora (Fecha, IdUsuario, Modulo, Accion, Descripcion) VALUES
('2026-10-20 09:10:00', 2, 'Login',         'InicioSesion',    'Sesion iniciada por mperez'),
('2026-10-20 09:15:00', 2, 'Ventas',        'Insertar',        'Se registro la factura FAC-000001'),
('2026-10-22 11:40:00', 2, 'Ventas',        'Insertar',        'Se registro la factura FAC-000002'),
('2026-10-25 16:00:00', NULL, 'Login',      'SesionFallida',   'Intento de acceso fallido: usuario no encontrado'),
('2026-10-25 16:05:00', 3, 'Ventas',        'Insertar',        'Se registro la factura FAC-000003 (venta ocasional)'),
('2026-10-26 08:45:00', 1, 'Productos',     'Insertar',        'Se creo el producto LIB-004 El tunel'),
('2026-10-28 10:30:00', 4, 'Ventas',        'Insertar',        'Se registro la factura FAC-000004'),
('2026-10-30 14:20:00', 1, 'Usuarios',      'Desactivar',      'Cuenta mgomez deshabilitada temporalmente'),
('2026-11-01 09:00:00', 1, 'Usuarios',      'Actualizar',      'Se reactivo la cuenta mgomez'),
('2026-11-02 12:10:00', 3, 'Ventas',        'Insertar',        'Se registro la factura FAC-000006');
GO

-- 5. CONSULTAS DE VERIFICACION

PRINT '1. Tablas creadas y cantidad de registros';
SELECT t.name AS Tabla,
       p.rows AS Registros
FROM sys.tables t
JOIN sys.partitions p ON p.object_id = t.object_id AND p.index_id IN (0,1)
ORDER BY t.name;
GO

PRINT '2. Relaciones (llaves foranes)';
SELECT
    fk.name              AS FK,
    tp.name              AS TablaOrigen,
    cp.name              AS ColumnaOrigen,
    tr.name              AS TablaReferenciada,
    cr.name              AS ColumnaReferenciada,
    fk.delete_referential_action_desc AS AlEliminar,
    fk.update_referential_action_desc AS AlActualizar
FROM sys.foreign_keys fk
JOIN sys.foreign_key_columns fkc ON fkc.constraint_object_id = fk.object_id
JOIN sys.tables tp ON tp.object_id = fkc.parent_object_id
JOIN sys.columns cp ON cp.object_id = fkc.parent_object_id AND cp.column_id = fkc.parent_column_id
JOIN sys.tables tr ON tr.object_id = fkc.referenced_object_id
JOIN sys.columns cr ON cr.object_id = fkc.referenced_object_id AND cr.column_id = fkc.referenced_column_id
ORDER BY tp.name, fk.name;
GO

PRINT '3. Productos con su categoria y proveedor (JOIN 3 tablas)';
SELECT p.Codigo,
       p.Nombre           AS Producto,
       p.TipoProducto,
       p.PrecioVenta,
       p.Stock,
       c.Nombre           AS Categoria,
       pr.Nombre          AS Proveedor,
       p.EsSujetoImpuesto,
       p.TasaImpuesto
FROM Productos p
JOIN Categorias  c  ON c.IdCategoria  = p.IdCategoria
JOIN Proveedores pr ON pr.IdProveedor  = p.IdProveedor
ORDER BY p.Codigo;
GO

PRINT '4. Facturas con cliente y usuario (JOIN)';
SELECT f.NumeroFactura,
       f.Fecha,
       ISNULL(cl.Nombre, 'Venta ocasional') AS Cliente,
       u.NombreCompleto     AS Atendio,
       u.Rol,
       f.Subtotal,
       f.ImpuestoTotal,
       f.Total
FROM Facturas f
LEFT JOIN Clientes  cl ON cl.IdCliente = f.IdCliente
JOIN Usuarios      u  ON u.IdUsuario  = f.IdUsuario
ORDER BY f.Fecha;
GO

PRINT '5. Detalle de facturas: precio, tasa e impuesto historico (JOIN 4 tablas)';
SELECT f.NumeroFactura,
       p.Codigo,
       p.Nombre            AS Producto,
       d.Cantidad,
       d.PrecioUnitario,
       d.Descuento,
       d.TasaImpuestoAplicada,
       d.ImpuestoLinea,
       (d.Cantidad * d.PrecioUnitario - d.Descuento) AS BaseLinea,
       p.PrecioVenta       AS PrecioActualProducto   -- solo comparacion
FROM DetalleFactura d
JOIN Facturas  f ON f.IdFactura  = d.IdFactura
JOIN Productos p ON p.IdProducto = d.IdProducto
ORDER BY f.NumeroFactura, p.Codigo;
GO

PRINT '6. Bitacora con el usuario responsable (JOIN)';
SELECT b.Fecha,
       ISNULL(u.NombreCompleto, 'Sin sesion (no autenticado)') AS Usuario,
       b.Modulo,
       b.Accion,
       b.Descripcion
FROM Bitacora b
LEFT JOIN Usuarios u ON u.IdUsuario = b.IdUsuario
ORDER BY b.Fecha;
GO

PRINT '7. Total vendido por producto';
SELECT p.Codigo,
       p.Nombre,
       SUM(d.Cantidad)        AS UnidadesVendidas,
       SUM(d.Cantidad * d.PrecioUnitario - d.Descuento) AS IngresoBruto,
       SUM(d.ImpuestoLinea)   AS ImpuestoSimulado
FROM DetalleFactura d
JOIN Productos p ON p.IdProducto = d.IdProducto
GROUP BY p.Codigo, p.Nombre
ORDER BY IngresoBruto DESC;
GO

PRINT '8. Existencias actuales (incluye productos sin ventas)';
SELECT p.Codigo,
       p.Nombre,
       p.Stock,
       ISNULL(SUM(d.Cantidad), 0) AS UnidadesVendidas
FROM Productos p
LEFT JOIN DetalleFactura d ON d.IdProducto = p.IdProducto
GROUP BY p.Codigo, p.Nombre, p.Stock
ORDER BY p.Codigo;
GO

-- 6. PRUEBAS DE RESTRICCIONES (10 Pruebas con Rollback automático)
DECLARE @aprobadas INT = 0;
DECLARE @falladas  INT = 0;
DECLARE @estado    VARCHAR(10);
DECLARE @detalle   VARCHAR(500);
DECLARE @num       INT;
DECLARE @msg       VARCHAR(400);

PRINT '9. Pruebas de integridad (cada una en su propia transaccion)';

-- 6.1 Stock negativo -> debe ser rechazado por CK_Productos_Stock
SET @estado = 'FALLIDA'; SET @detalle = ''; SET @num = NULL; SET @msg = NULL;
BEGIN TRANSACTION;
BEGIN TRY
    UPDATE Productos SET Stock = -5 WHERE IdProducto = 1;
    SET @detalle = 'La operacion se ejecuto sin error: la restriccion CK_Productos_Stock NO actuo';
END TRY
BEGIN CATCH
    SET @num = ERROR_NUMBER(); SET @msg = ERROR_MESSAGE();
    IF @num = 547 AND @msg LIKE '%CK_Productos_Stock%'
    BEGIN
        SET @estado = 'APROBADA';
        SET @detalle = 'Rechazado por la restriccion CK_Productos_Stock';
    END
    ELSE
        SET @detalle = 'Error distinto al esperado (numero ' + CAST(@num AS VARCHAR(11)) + '): ' + ISNULL(@msg, '');
END CATCH
IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
IF @estado = 'APROBADA' SET @aprobadas = @aprobadas + 1; ELSE SET @falladas = @falladas + 1;
PRINT @estado + ' 6.1 - Stock negativo. ' + @detalle;

-- 6.2 Precio cero -> debe ser rechazado por CK_Productos_Precio
SET @estado = 'FALLIDA'; SET @detalle = ''; SET @num = NULL; SET @msg = NULL;
BEGIN TRANSACTION;
BEGIN TRY
    UPDATE Productos SET PrecioVenta = 0 WHERE IdProducto = 1;
    SET @detalle = 'La operacion se ejecuto sin error: la restriccion CK_Productos_Precio NO actuo';
END TRY
BEGIN CATCH
    SET @num = ERROR_NUMBER(); SET @msg = ERROR_MESSAGE();
    IF @num = 547 AND @msg LIKE '%CK_Productos_Precio%'
    BEGIN
        SET @estado = 'APROBADA';
        SET @detalle = 'Rechazado por la restriccion CK_Productos_Precio';
    END
    ELSE
        SET @detalle = 'Error distinto al esperado (numero ' + CAST(@num AS VARCHAR(11)) + '): ' + ISNULL(@msg, '');
END CATCH
IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
IF @estado = 'APROBADA' SET @aprobadas = @aprobadas + 1; ELSE SET @falladas = @falladas + 1;
PRINT @estado + ' 6.2 - Precio igual a cero. ' + @detalle;

-- 6.3 Nombre de usuario duplicado -> UQ_Usuarios_NombreUsuario (2627)
SET @estado = 'FALLIDA'; SET @detalle = ''; SET @num = NULL; SET @msg = NULL;
BEGIN TRANSACTION;
BEGIN TRY
    INSERT INTO Usuarios (NombreCompleto, NombreUsuario, ContrasenaHash, Sal, Iteraciones, Rol)
    VALUES ('Duplicado', 'admin', 0x01, 0x01, 100000, 'Vendedor');
    SET @detalle = 'La operacion se ejecuto sin error: el UNIQUE UQ_Usuarios_NombreUsuario NO actuo';
END TRY
BEGIN CATCH
    SET @num = ERROR_NUMBER(); SET @msg = ERROR_MESSAGE();
    IF @num = 2627 AND @msg LIKE '%UQ_Usuarios_NombreUsuario%'
    BEGIN
        SET @estado = 'APROBADA';
        SET @detalle = 'Rechazado por la restriccion UNIQUE UQ_Usuarios_NombreUsuario';
    END
    ELSE
        SET @detalle = 'Error distinto al esperado (numero ' + CAST(@num AS VARCHAR(11)) + '): ' + ISNULL(@msg, '');
END CATCH
IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
IF @estado = 'APROBADA' SET @aprobadas = @aprobadas + 1; ELSE SET @falladas = @falladas + 1;
PRINT @estado + ' 6.3 - Nombre de usuario duplicado. ' + @detalle;

-- 6.4 Cedula duplicada -> UQ_Clientes_Cedula (2627)
SET @estado = 'FALLIDA'; SET @detalle = ''; SET @num = NULL; SET @msg = NULL;
BEGIN TRANSACTION;
BEGIN TRY
    INSERT INTO Clientes (Nombre, Cedula) VALUES ('Otro cliente', '8-712-1345');
    SET @detalle = 'La operacion se ejecuto sin error: el UNIQUE UQ_Clientes_Cedula NO actuo';
END TRY
BEGIN CATCH
    SET @num = ERROR_NUMBER(); SET @msg = ERROR_MESSAGE();
    IF @num = 2627 AND @msg LIKE '%UQ_Clientes_Cedula%'
    BEGIN
        SET @estado = 'APROBADA';
        SET @detalle = 'Rechazado por la restriccion UNIQUE UQ_Clientes_Cedula';
    END
    ELSE
        SET @detalle = 'Error distinto al esperado (numero ' + CAST(@num AS VARCHAR(11)) + '): ' + ISNULL(@msg, '');
END CATCH
IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
IF @estado = 'APROBADA' SET @aprobadas = @aprobadas + 1; ELSE SET @falladas = @falladas + 1;
PRINT @estado + ' 6.4 - Cedula duplicada. ' + @detalle;

-- 6.5 Configuracion ITBMS inconsistente -> CK_Productos_ITBMS (547)

SET @estado = 'FALLIDA'; SET @detalle = ''; SET @num = NULL; SET @msg = NULL;
BEGIN TRANSACTION;
BEGIN TRY
    INSERT INTO Productos
    (Codigo, Nombre, TipoProducto, PrecioVenta, Stock, IdCategoria, IdProveedor, EsSujetoImpuesto, TasaImpuesto)
    VALUES ('LIB-999', 'Producto inconsistente', 'Libro', 10.00, 1, 1, 1, 0, 7.00);
    SET @detalle = 'La operacion se ejecuto sin error: la restriccion CK_Productos_ITBMS NO actuo';
END TRY
BEGIN CATCH
    SET @num = ERROR_NUMBER(); SET @msg = ERROR_MESSAGE();
    IF @num = 547 AND @msg LIKE '%CK_Productos_ITBMS%'
    BEGIN
        SET @estado = 'APROBADA';
        SET @detalle = 'Rechazado por la restriccion CK_Productos_ITBMS';
    END
    ELSE
        SET @detalle = 'Error distinto al esperado (numero ' + CAST(@num AS VARCHAR(11)) + '): ' + ISNULL(@msg, '');
END CATCH
IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
IF @estado = 'APROBADA' SET @aprobadas = @aprobadas + 1; ELSE SET @falladas = @falladas + 1;
PRINT @estado + ' 6.5 - Configuracion ITBMS inconsistente. ' + @detalle;

-- 6.6 Borrar un producto que ya se vendio -> FK_Detalle_Productos (547)
SET @estado = 'FALLIDA'; SET @detalle = ''; SET @num = NULL; SET @msg = NULL;
BEGIN TRANSACTION;
BEGIN TRY
    DELETE FROM Productos WHERE IdProducto = 1;
    SET @detalle = 'La operacion se ejecuto sin error: la FK FK_Detalle_Productos NO actuo';
END TRY
BEGIN CATCH
    SET @num = ERROR_NUMBER(); SET @msg = ERROR_MESSAGE();
    IF @num = 547 AND @msg LIKE '%FK_Detalle_Productos%'
    BEGIN
        SET @estado = 'APROBADA';
        SET @detalle = 'Rechazado por la llave foranea FK_Detalle_Productos';
    END
    ELSE
        SET @detalle = 'Error distinto al esperado (numero ' + CAST(@num AS VARCHAR(11)) + '): ' + ISNULL(@msg, '');
END CATCH
IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
IF @estado = 'APROBADA' SET @aprobadas = @aprobadas + 1; ELSE SET @falladas = @falladas + 1;
PRINT @estado + ' 6.6 - Borrado de producto vendido. ' + @detalle;

-- 6.7 Borrar un cliente con facturas -> FK_Facturas_Clientes (547)
SET @estado = 'FALLIDA'; SET @detalle = ''; SET @num = NULL; SET @msg = NULL;
BEGIN TRANSACTION;
BEGIN TRY
    DELETE FROM Clientes WHERE IdCliente = 1;
    SET @detalle = 'La operacion se ejecuto sin error: la FK FK_Facturas_Clientes NO actuo';
END TRY
BEGIN CATCH
    SET @num = ERROR_NUMBER(); SET @msg = ERROR_MESSAGE();
    IF @num = 547 AND @msg LIKE '%FK_Facturas_Clientes%'
    BEGIN
        SET @estado = 'APROBADA';
        SET @detalle = 'Rechazado por la llave foranea FK_Facturas_Clientes';
    END
    ELSE
        SET @detalle = 'Error distinto al esperado (numero ' + CAST(@num AS VARCHAR(11)) + '): ' + ISNULL(@msg, '');
END CATCH
IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
IF @estado = 'APROBADA' SET @aprobadas = @aprobadas + 1; ELSE SET @falladas = @falladas + 1;
PRINT @estado + ' 6.7 - Borrado de cliente con facturas. ' + @detalle;

-- 9.8 Borrar una factura -> FK_Detalle_Facturas (547)
SET @estado = 'FALLIDA'; SET @detalle = ''; SET @num = NULL; SET @msg = NULL;
BEGIN TRANSACTION;
BEGIN TRY
    DELETE FROM Facturas WHERE IdFactura = 1;
    SET @detalle = 'La operacion se ejecuto sin error: la FK FK_Detalle_Facturas NO actuo';
END TRY
BEGIN CATCH
    SET @num = ERROR_NUMBER(); SET @msg = ERROR_MESSAGE();
    IF @num = 547 AND @msg LIKE '%FK_Detalle_Facturas%'
    BEGIN
        SET @estado = 'APROBADA';
        SET @detalle = 'Rechazado por la llave foranea FK_Detalle_Facturas';
    END
    ELSE
        SET @detalle = 'Error distinto al esperado (numero ' + CAST(@num AS VARCHAR(11)) + '): ' + ISNULL(@msg, '');
END CATCH
IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
IF @estado = 'APROBADA' SET @aprobadas = @aprobadas + 1; ELSE SET @falladas = @falladas + 1;
PRINT @estado + ' 6.8 - Borrado de factura. ' + @detalle;

-- 6.9 Borrar un usuario con historial -> FK (547) Protegido por FK de Facturas o Bitácora
SET @estado = 'FALLIDA'; SET @detalle = ''; SET @num = NULL; SET @msg = NULL;
BEGIN TRANSACTION;
BEGIN TRY
    DELETE FROM Usuarios WHERE IdUsuario = 2;
    SET @detalle = 'La operacion se ejecuto sin error: las FK de Usuarios NO actuaron';
END TRY
BEGIN CATCH
    SET @num = ERROR_NUMBER(); SET @msg = ERROR_MESSAGE();
    IF @num = 547 AND (@msg LIKE '%FK_Facturas_Usuarios%' OR @msg LIKE '%FK_Bitacora_Usuarios%')
    BEGIN
        SET @estado = 'APROBADA';
        SET @detalle = 'Rechazado por la llave foranea ' +
                       CASE WHEN @msg LIKE '%FK_Facturas_Usuarios%' THEN 'FK_Facturas_Usuarios'
                            ELSE 'FK_Bitacora_Usuarios' END;
    END
    ELSE
        SET @detalle = 'Error distinto al esperado (numero ' + CAST(@num AS VARCHAR(11)) + '): ' + ISNULL(@msg, '');
END CATCH
IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
IF @estado = 'APROBADA' SET @aprobadas = @aprobadas + 1; ELSE SET @falladas = @falladas + 1;
PRINT @estado + ' 6.9 - Borrado de usuario con historial. ' + @detalle;

-- 6.10 Factura con total inconsistente -> CK_Facturas_Suma (547)
SET @estado = 'FALLIDA'; SET @detalle = ''; SET @num = NULL; SET @msg = NULL;
BEGIN TRANSACTION;
BEGIN TRY
    INSERT INTO Facturas (NumeroFactura, Fecha, IdCliente, IdUsuario, Subtotal, ImpuestoTotal, Total)
    VALUES ('FAC-999999', GETDATE(), NULL, 1, 10.00, 0.70, 99.00);
    SET @detalle = 'La operacion se ejecuto sin error: la restriccion CK_Facturas_Suma NO actuo';
END TRY
BEGIN CATCH
    SET @num = ERROR_NUMBER(); SET @msg = ERROR_MESSAGE();
    IF @num = 547 AND @msg LIKE '%CK_Facturas_Suma%'
    BEGIN
        SET @estado = 'APROBADA';
        SET @detalle = 'Rechazado por la restriccion CK_Facturas_Suma';
    END
    ELSE
        SET @detalle = 'Error distinto al esperado (numero ' + CAST(@num AS VARCHAR(11)) + '): ' + ISNULL(@msg, '');
END CATCH
IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
IF @estado = 'APROBADA' SET @aprobadas = @aprobadas + 1; ELSE SET @falladas = @falladas + 1;
PRINT @estado + ' 6.10 - Total de factura inconsistente. ' + @detalle;

-- RESUMEN FINAL
PRINT '';
PRINT 'RESUMEN DE LAS 10 PRUEBAS';
PRINT 'Aprobadas : ' + CAST(@aprobadas AS VARCHAR(11));
PRINT 'Fallidas  : ' + CAST(@falladas AS VARCHAR(11));

IF @falladas = 0 AND @aprobadas = 10
    PRINT 'Script RefugioDelLector.sql ejecutado correctamente (10/10 pruebas aprobadas)';
ELSE
    PRINT 'ATENCION: ' + CAST(@falladas AS VARCHAR(11)) + ' prueba(s) FALLARON y ' +
          CAST(@aprobadas AS VARCHAR(11)) + ' aprobaron. NO dar por valida la instalacion hasta corregir.';
GO
