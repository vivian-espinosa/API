using System;
using System.Data;
using System.Data.SqlClient;

namespace RefugiodelLector
{
    public class ProveedorBD : ConexionBD
    {
        // Se consultan los registros según los filtros.
        public DataTable Listar(string buscar)
        {
            cmd.Parameters.Clear(); // Se borran los parámetros anteriores para no mezclarlos con esta consulta.
            cmd.CommandText = "SELECT IdProveedor, Nombre, Telefono, Correo, Direccion " +
                "FROM Proveedores WHERE Nombre LIKE @buscar ORDER BY IdProveedor ASC";
            cmd.Parameters.AddWithValue("@buscar", "%" + buscar + "%"); // El parámetro recibe el valor por separado, sin pegarlo al texto SQL.
            DataSet ds = new DataSet();
            using (SqlDataAdapter da = new SqlDataAdapter(cmd)) // El adaptador ejecuta la consulta y permite cargar sus resultados en una tabla.
            {
                da.Fill(ds);
            }
            return ds.Tables[0]; // Se devuelve la primera tabla del DataSet.
        }

        // Se guarda el registro nuevo y se anota en la bitácora.
        public bool Insertar(Proveedor p)
        {
            cmd.Parameters.Clear();
            cmd.CommandText = "INSERT INTO Proveedores (Nombre, Telefono, Correo, Direccion) " +
                "VALUES (@nombre, @telefono, @correo, @direccion)";
            cmd.Parameters.AddWithValue("@nombre", p.Nombre);
            cmd.Parameters.AddWithValue("@telefono", p.Telefono);
            cmd.Parameters.AddWithValue("@correo", p.Correo);
            cmd.Parameters.AddWithValue("@direccion", p.Direccion);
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
                            entrada.Modulo = "Proveedores";
                            entrada.Accion = "Insertar";
                            entrada.Descripcion = "Proveedor creado: " + p.Nombre;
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
        public bool Actualizar(Proveedor p)
        {
            cmd.Parameters.Clear();
            cmd.CommandText = "UPDATE Proveedores SET Nombre = @nombre, Telefono = @telefono, " +
                "Correo = @correo, Direccion = @direccion WHERE IdProveedor = @id";
            cmd.Parameters.AddWithValue("@nombre", p.Nombre);
            cmd.Parameters.AddWithValue("@telefono", p.Telefono);
            cmd.Parameters.AddWithValue("@correo", p.Correo);
            cmd.Parameters.AddWithValue("@direccion", p.Direccion);
            cmd.Parameters.AddWithValue("@id", p.IdProveedor);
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
                            entrada.Modulo = "Proveedores";
                            entrada.Accion = "Actualizar";
                            entrada.Descripcion = "Proveedor actualizado. ID: " + p.IdProveedor;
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

        // Se elimina por ID, siempre que no tenga registros relacionados.
        public bool Eliminar(int id)
        {
            cmd.Parameters.Clear();
            cmd.CommandText = "DELETE FROM Proveedores WHERE IdProveedor = @id";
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
                            entrada.Modulo = "Proveedores";
                            entrada.Accion = "Eliminar";
                            entrada.Descripcion = "Proveedor eliminado. ID: " + id;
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
