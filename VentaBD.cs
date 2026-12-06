using System;
using System.Data;
using System.Data.SqlClient;

namespace RefugiodelLector
{
    public class VentaBD : ConexionBD
    {
        // Se consultan los clientes activos para la venta.
        public DataTable ListarClientes()
        {
            cmd.Parameters.Clear(); // Se borran los parámetros anteriores para no mezclarlos con esta consulta.
            cmd.CommandText = "SELECT IdCliente, Nombre FROM Clientes WHERE Activo = 1 ORDER BY Nombre";
            DataTable tabla = new DataTable();
            using (SqlDataAdapter adaptador = new SqlDataAdapter(cmd)) // El adaptador ejecuta la consulta y permite cargar sus resultados en una tabla.
                adaptador.Fill(tabla);
            return tabla;
        }

        // Se consultan los productos activos con stock disponible.
        public DataTable ListarProductos()
        {
            cmd.Parameters.Clear();
            cmd.CommandText = "SELECT IdProducto, Codigo + ' - ' + Nombre AS Producto, PrecioVenta, Stock, " +
                "TasaImpuesto FROM Productos WHERE Activo = 1 AND Stock > 0 ORDER BY Nombre";
            DataTable tabla = new DataTable();
            using (SqlDataAdapter adaptador = new SqlDataAdapter(cmd))
                adaptador.Fill(tabla);
            return tabla;
        }

        // Se consultan las facturas con su cliente y vendedor.
        public DataTable ListarHistorial()
        {
            cmd.Parameters.Clear();
            cmd.CommandText = "SELECT f.NumeroFactura, f.Fecha, COALESCE(c.Nombre, 'Cliente ocasional') AS Cliente, " +
                "u.NombreCompleto AS Usuario, f.Subtotal, f.ImpuestoTotal, f.Total FROM Facturas f " +
                "LEFT JOIN Clientes c ON f.IdCliente = c.IdCliente " +
                "INNER JOIN Usuarios u ON f.IdUsuario = u.IdUsuario ORDER BY f.Fecha DESC, f.IdFactura DESC";
            DataTable tabla = new DataTable();
            using (SqlDataAdapter adaptador = new SqlDataAdapter(cmd))
                adaptador.Fill(tabla);
            return tabla;
        }

        // Se combinan productos, categorías y proveedores para el reporte.
        public DataTable ListarReporteProductos()
        {
            cmd.Parameters.Clear();
            cmd.CommandText = "SELECT p.Codigo, p.Nombre AS Producto, p.TipoProducto, p.PrecioVenta, p.Stock, " +
                "c.Nombre AS Categoria, pr.Nombre AS Proveedor, " +
                "CASE WHEN p.EsSujetoImpuesto = 0 THEN 'Exento' " +
                "WHEN p.TasaImpuesto = FLOOR(p.TasaImpuesto) THEN CONVERT(varchar(10), CONVERT(int, p.TasaImpuesto)) + '%' " +
                "ELSE CONVERT(varchar(10), p.TasaImpuesto) + '%' END AS ITBMS " +
                "FROM Productos p INNER JOIN Categorias c ON p.IdCategoria = c.IdCategoria " +
                "INNER JOIN Proveedores pr ON p.IdProveedor = pr.IdProveedor " +
                "WHERE p.Activo = 1 ORDER BY p.Nombre, p.Codigo";
            DataTable tabla = new DataTable();
            using (SqlDataAdapter adaptador = new SqlDataAdapter(cmd))
                adaptador.Fill(tabla);
            return tabla;
        }

        // Se guarda la factura con sus detalles, el descuento de stock y la bitácora.
        public string Registrar(Venta venta)
        {
            if (venta.Detalles.Count == 0)
                throw new InvalidOperationException("Agregue al menos un producto.");
            if (venta.Total > 99999999.99m)
                throw new InvalidOperationException("El total supera el importe máximo de una factura.");

            try
            {
                con.Open();
                // Se inicia la transacción para guardar todos los cambios juntos.
                using (SqlTransaction transaccion = con.BeginTransaction())
                {
                    cmd.Transaction = transaccion; // Las instrucciones de cmd usarán esta misma transacción.
                    try
                    {
                        string numero = GenerarNumeroFactura();
                        int idFactura = InsertarFactura(venta, numero);
                        foreach (DetalleVenta detalle in venta.Detalles)
                        {
                            DescontarStock(detalle);
                            InsertarDetalle(idFactura, detalle);
                        }
                        Bitacora entrada = new Bitacora();
                        entrada.IdUsuario = venta.IdUsuario;
                        entrada.Modulo = "Ventas";
                        entrada.Accion = "Registrar";
                        entrada.Descripcion = "Factura registrada: " + numero;
                        BitacoraBD.Registrar(con, transaccion, entrada); // La bitácora se guarda junto con el cambio, dentro de la misma transacción.
                        transaccion.Commit(); // Se confirman los cambios en la base de datos.
                        return numero;
                    }
                    catch
                    {
                        if (transaccion.Connection != null)
                            transaccion.Rollback(); // Se deshacen los cambios de la transacción si ocurrió un error.
                        throw;
                    }
                    finally { cmd.Transaction = null; } // Se quita la transacción del comando cuando ya terminó.
                }
            }
            finally { con.Close(); }
        }

        // Se genera el siguiente número de factura con FAC-.
        private string GenerarNumeroFactura()
        {
            cmd.Parameters.Clear();
            cmd.CommandText = "SELECT COALESCE(MAX(TRY_CONVERT(bigint, SUBSTRING(NumeroFactura, 5, 11))), 0) " +
                "FROM Facturas WITH (TABLOCKX, HOLDLOCK) WHERE NumeroFactura LIKE 'FAC-[0-9]%' " +
                "AND SUBSTRING(NumeroFactura, 5, 11) NOT LIKE '%[^0-9]%'";
            long siguiente = Convert.ToInt64(cmd.ExecuteScalar()) + 1; // ExecuteScalar devuelve un solo valor: la primera columna de la primera fila.
            if (siguiente > 99999999999L)
                throw new InvalidOperationException("Se agotó la numeración de facturas.");
            return "FAC-" + siguiente.ToString("D6", System.Globalization.CultureInfo.InvariantCulture); // D6 agrega ceros hasta completar al menos seis dígitos, por ejemplo FAC-000007.
        }

        // Se guarda la factura y se obtiene su ID para los detalles.
        private int InsertarFactura(Venta venta, string numero)
        {
            cmd.Parameters.Clear();
            cmd.CommandText = "INSERT INTO Facturas (NumeroFactura, IdCliente, IdUsuario, Subtotal, ImpuestoTotal, Total) " +
                "OUTPUT INSERTED.IdFactura SELECT @numero, @cliente, @usuario, @subtotal, @impuesto, @total " +
                "WHERE EXISTS (SELECT 1 FROM Usuarios WITH (UPDLOCK) WHERE IdUsuario = @usuario AND Activo = 1) " +
                "AND (@cliente IS NULL OR EXISTS (SELECT 1 FROM Clientes WITH (UPDLOCK) WHERE IdCliente = @cliente AND Activo = 1))";
            cmd.Parameters.AddWithValue("@numero", numero); // El parámetro recibe el valor por separado, sin pegarlo al texto SQL.
            cmd.Parameters.Add("@cliente", SqlDbType.Int).Value = (object)venta.IdCliente ?? DBNull.Value; // DBNull.Value representa un NULL para SQL Server.
            cmd.Parameters.AddWithValue("@usuario", venta.IdUsuario);
            cmd.Parameters.AddWithValue("@subtotal", venta.Subtotal);
            cmd.Parameters.AddWithValue("@impuesto", venta.ImpuestoTotal);
            cmd.Parameters.AddWithValue("@total", venta.Total);
            object id = cmd.ExecuteScalar();
            if (id == null)
                throw new InvalidOperationException("El cliente o el usuario de la venta ya no está activo.");
            return Convert.ToInt32(id);
        }

        // Se comprueba precio, impuesto y stock antes de descontar la cantidad.
        private void DescontarStock(DetalleVenta detalle)
        {
            cmd.Parameters.Clear();
            cmd.CommandText = "UPDATE Productos SET Stock = Stock - @cantidad " +
                "WHERE IdProducto = @producto AND Activo = 1 AND Stock >= @cantidad " +
                "AND PrecioVenta = @precio AND TasaImpuesto = @tasa";
            cmd.Parameters.AddWithValue("@producto", detalle.IdProducto);
            cmd.Parameters.AddWithValue("@cantidad", detalle.Cantidad);
            cmd.Parameters.AddWithValue("@precio", detalle.PrecioUnitario);
            cmd.Parameters.AddWithValue("@tasa", detalle.TasaImpuestoAplicada);
            if (cmd.ExecuteNonQuery() == 0) // ExecuteNonQuery devuelve la cantidad de filas afectadas por el cambio.
                throw new InvalidOperationException("Cambió el precio, el impuesto o la disponibilidad de " +
                    detalle.Producto + ". Cancela el carrito y vuelve a agregar los productos.");
        }

        // Se guarda el detalle con el ID de la factura.
        private void InsertarDetalle(int idFactura, DetalleVenta detalle)
        {
            cmd.Parameters.Clear();
            cmd.CommandText = "INSERT INTO DetalleFactura (IdFactura, IdProducto, Cantidad, PrecioUnitario, " +
                "Descuento, TasaImpuestoAplicada, ImpuestoLinea) VALUES " +
                "(@factura, @producto, @cantidad, @precio, @descuento, @tasa, @impuesto)";
            cmd.Parameters.AddWithValue("@factura", idFactura);
            cmd.Parameters.AddWithValue("@producto", detalle.IdProducto);
            cmd.Parameters.AddWithValue("@cantidad", detalle.Cantidad);
            cmd.Parameters.AddWithValue("@precio", detalle.PrecioUnitario);
            cmd.Parameters.AddWithValue("@descuento", detalle.Descuento);
            cmd.Parameters.AddWithValue("@tasa", detalle.TasaImpuestoAplicada);
            cmd.Parameters.AddWithValue("@impuesto", detalle.Impuesto);
            cmd.ExecuteNonQuery();
        }
    }
}
