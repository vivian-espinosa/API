using System;
using System.Data;
using System.Data.SqlClient;

namespace RefugiodelLector
{
    public class ProductoBD : ConexionBD
    {
        // Se consultan los registros según los filtros.
        public DataTable Listar(string buscar)
        {
            cmd.Parameters.Clear(); // Se borran los parámetros anteriores para no mezclarlos con esta consulta.
            cmd.CommandText = "SELECT p.*, c.Nombre AS Categoria, pr.Nombre AS Proveedor " +
                "FROM Productos p JOIN Categorias c ON c.IdCategoria = p.IdCategoria " +
                "JOIN Proveedores pr ON pr.IdProveedor = p.IdProveedor " +
                "WHERE p.Activo = 1 AND (p.Nombre LIKE @buscar OR p.Codigo LIKE @buscar) ORDER BY p.Nombre";
            cmd.Parameters.AddWithValue("@buscar", "%" + buscar + "%"); // El parámetro recibe el valor por separado, sin pegarlo al texto SQL.
            DataSet ds = new DataSet();
            using (SqlDataAdapter da = new SqlDataAdapter(cmd)) // El adaptador ejecuta la consulta y permite cargar sus resultados en una tabla.
            {
                da.Fill(ds);
            }
            return ds.Tables[0]; // Se devuelve la primera tabla del DataSet.
        }

        // Se guarda el registro nuevo y se anota en la bitácora.
        public bool Insertar(Producto p)
        {
            cmd.Parameters.Clear();
            cmd.CommandText = "INSERT INTO Productos (Codigo, Nombre, Descripcion, TipoProducto, PrecioVenta, " +
                "Stock, IdCategoria, IdProveedor, EsSujetoImpuesto, TasaImpuesto, RutaImagen) " +
                "VALUES (@codigo, @nombre, @descripcion, @tipo, @precio, @stock, @categoria, @proveedor, @impuesto, @tasa, @ruta)";

            cmd.Parameters.AddWithValue("@codigo", p.Codigo);
            cmd.Parameters.AddWithValue("@nombre", p.Nombre);
            cmd.Parameters.AddWithValue("@descripcion", string.IsNullOrEmpty(p.Descripcion) ? (object)DBNull.Value : p.Descripcion);
            cmd.Parameters.AddWithValue("@tipo", p.TipoProducto);

            cmd.Parameters.Add("@precio", SqlDbType.Decimal).Value = p.PrecioVenta;
            cmd.Parameters["@precio"].Precision = 10;
            cmd.Parameters["@precio"].Scale = 2;

            cmd.Parameters.AddWithValue("@stock", p.Stock);
            cmd.Parameters.AddWithValue("@categoria", p.IdCategoria);
            cmd.Parameters.AddWithValue("@proveedor", p.IdProveedor);
            cmd.Parameters.AddWithValue("@impuesto", p.EsSujetoImpuesto);

            cmd.Parameters.Add("@tasa", SqlDbType.Decimal).Value = p.TasaImpuesto;
            cmd.Parameters["@tasa"].Precision = 5;
            cmd.Parameters["@tasa"].Scale = 2;

            // Manejo de la ruta de la imagen (si está vacía, manda NULL a la BD)
            cmd.Parameters.AddWithValue("@ruta", string.IsNullOrEmpty(p.RutaImagen) ? (object)DBNull.Value : p.RutaImagen);

            if (!Sesion.IdUsuarioActual.HasValue) // HasValue indica si el ID tiene un número en lugar de null.
                throw new InvalidOperationException("Debe iniciar sesión antes de guardar cambios.");
            try
            {
                con.Open();
                // Se inicia la transacción para guardar todos los cambios juntos.
                using (SqlTransaction transaccion = con.BeginTransaction())
                {
                    cmd.Transaction = transaccion; // Las instrucciones de cmd usarán esta misma transacción.
                    try
                    {
                        int filas = cmd.ExecuteNonQuery(); // ExecuteNonQuery devuelve la cantidad de filas afectadas por el cambio.
                        if (filas > 0)
                        {
                            Bitacora entrada = new Bitacora();
                            entrada.IdUsuario = Sesion.IdUsuarioActual;
                            entrada.Modulo = "Productos";
                            entrada.Accion = "Insertar";
                            entrada.Descripcion = "Producto creado: " + p.Codigo;
                            BitacoraBD.Registrar(con, transaccion, entrada); // La bitácora se guarda junto con el cambio, dentro de la misma transacción.
                        }
                        transaccion.Commit(); // Se confirman los cambios en la base de datos.
                        return filas > 0;
                    }
                    catch
                    {
                        transaccion.Rollback(); // Se deshacen los cambios de la transacción si ocurrió un error.
                        throw;
                    }
                    finally { cmd.Transaction = null; } // Se quita la transacción del comando cuando ya terminó.
                }
            }
            finally { con.Close(); }
        }

        // Se actualiza el registro según su ID.
        public bool Actualizar(Producto p)
        {
            cmd.Parameters.Clear();
            cmd.CommandText = "UPDATE Productos SET Codigo = @codigo, Nombre = @nombre, Descripcion = @descripcion, " +
                "TipoProducto = @tipo, PrecioVenta = @precio, Stock = @stock, IdCategoria = @categoria, " +
                "IdProveedor = @proveedor, EsSujetoImpuesto = @impuesto, TasaImpuesto = @tasa, RutaImagen = @ruta " +
                "WHERE IdProducto = @id AND Activo = 1";

            cmd.Parameters.AddWithValue("@id", p.IdProducto);
            cmd.Parameters.AddWithValue("@codigo", p.Codigo);
            cmd.Parameters.AddWithValue("@nombre", p.Nombre);
            cmd.Parameters.AddWithValue("@descripcion", string.IsNullOrEmpty(p.Descripcion) ? (object)DBNull.Value : p.Descripcion);
            cmd.Parameters.AddWithValue("@tipo", p.TipoProducto);

            cmd.Parameters.Add("@precio", SqlDbType.Decimal).Value = p.PrecioVenta;
            cmd.Parameters["@precio"].Precision = 10;
            cmd.Parameters["@precio"].Scale = 2;

            cmd.Parameters.AddWithValue("@stock", p.Stock);
            cmd.Parameters.AddWithValue("@categoria", p.IdCategoria);
            cmd.Parameters.AddWithValue("@proveedor", p.IdProveedor);
            cmd.Parameters.AddWithValue("@impuesto", p.EsSujetoImpuesto);

            cmd.Parameters.Add("@tasa", SqlDbType.Decimal).Value = p.TasaImpuesto;
            cmd.Parameters["@tasa"].Precision = 5;
            cmd.Parameters["@tasa"].Scale = 2;

            // Manejo de la ruta de la imagen en la actualización
            cmd.Parameters.AddWithValue("@ruta", string.IsNullOrEmpty(p.RutaImagen) ? (object)DBNull.Value : p.RutaImagen);

            if (!Sesion.IdUsuarioActual.HasValue)
                throw new InvalidOperationException("Debe iniciar sesión antes de guardar cambios.");
            try
            {
                con.Open();
                // Se inicia la transacción para guardar todos los cambios juntos.
                using (SqlTransaction transaccion = con.BeginTransaction())
                {
                    cmd.Transaction = transaccion;
                    try
                    {
                        int filas = cmd.ExecuteNonQuery();
                        if (filas > 0)
                        {
                            Bitacora entrada = new Bitacora();
                            entrada.IdUsuario = Sesion.IdUsuarioActual;
                            entrada.Modulo = "Productos";
                            entrada.Accion = "Actualizar";
                            entrada.Descripcion = "Producto actualizado. ID: " + p.IdProducto;
                            BitacoraBD.Registrar(con, transaccion, entrada);
                        }
                        transaccion.Commit(); // Se confirman los cambios en la base de datos.
                        return filas > 0;
                    }
                    catch
                    {
                        transaccion.Rollback();
                        throw;
                    }
                    finally { cmd.Transaction = null; }
                }
            }
            finally { con.Close(); }
        }

        // Se cambia Activo a 0 sin borrar el registro.
        public bool Desactivar(int id)
        {
            cmd.Parameters.Clear();
            cmd.CommandText = "UPDATE Productos SET Activo = 0 WHERE IdProducto = @id AND Activo = 1";
            cmd.Parameters.AddWithValue("@id", id);
            if (!Sesion.IdUsuarioActual.HasValue)
                throw new InvalidOperationException("Debe iniciar sesión antes de guardar cambios.");
            try
            {
                con.Open();
                // Se inicia la transacción para guardar todos los cambios juntos.
                using (SqlTransaction transaccion = con.BeginTransaction())
                {
                    cmd.Transaction = transaccion;
                    try
                    {
                        int filas = cmd.ExecuteNonQuery();
                        if (filas > 0)
                        {
                            Bitacora entrada = new Bitacora();
                            entrada.IdUsuario = Sesion.IdUsuarioActual;
                            entrada.Modulo = "Productos";
                            entrada.Accion = "Desactivar";
                            entrada.Descripcion = "Producto desactivado. ID: " + id;
                            BitacoraBD.Registrar(con, transaccion, entrada);
                        }
                        transaccion.Commit(); // Se confirman los cambios en la base de datos.
                        return filas > 0;
                    }
                    catch
                    {
                        transaccion.Rollback();
                        throw;
                    }
                    finally { cmd.Transaction = null; }
                }
            }
            finally { con.Close(); }
        }
    }
}