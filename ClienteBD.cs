using System;
using System.Data;
using System.Data.SqlClient;

namespace RefugiodelLector
{
    public class ClienteBD : ConexionBD
    {
        // Se consultan los registros según los filtros.
        public DataTable Listar(string buscar)
        {
            cmd.Parameters.Clear(); // Se borran los parámetros anteriores para no mezclarlos con esta consulta.
            cmd.CommandText = "SELECT IdCliente, Nombre, Cedula, Telefono, Correo, Activo, " +
                "CASE WHEN Activo = 1 THEN 'Activo' ELSE 'Inactivo' END AS Estado " +
                "FROM Clientes WHERE Nombre LIKE @buscar OR Cedula LIKE @buscar ORDER BY IdCliente ASC";
            cmd.Parameters.AddWithValue("@buscar", "%" + buscar + "%"); // El parámetro recibe el valor por separado, sin pegarlo al texto SQL.
            DataSet ds = new DataSet();
            using (SqlDataAdapter da = new SqlDataAdapter(cmd)) // El adaptador ejecuta la consulta y permite cargar sus resultados en una tabla.
            {
                da.Fill(ds);
            }
            return ds.Tables[0]; // Se devuelve la primera tabla del DataSet.
        }

        // Se guarda el registro nuevo y se anota en la bitácora.
        public bool Insertar(Cliente c)
        {
            cmd.Parameters.Clear();
            cmd.CommandText = "INSERT INTO Clientes (Nombre, Cedula, Telefono, Correo, Activo) " +
                "VALUES (@nombre, @cedula, @telefono, @correo, @activo)";
            cmd.Parameters.AddWithValue("@nombre", c.Nombre);
            cmd.Parameters.AddWithValue("@cedula", c.Cedula);
            cmd.Parameters.AddWithValue("@telefono", c.Telefono);
            cmd.Parameters.AddWithValue("@correo", c.Correo);
            cmd.Parameters.AddWithValue("@activo", c.Activo);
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
                            entrada.Modulo = "Clientes";
                            entrada.Accion = "Insertar";
                            entrada.Descripcion = "Cliente creado: " + c.Cedula;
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
        public bool Actualizar(Cliente c)
        {
            cmd.Parameters.Clear();
            cmd.CommandText = "UPDATE Clientes SET Nombre = @nombre, Cedula = @cedula, " +
                "Telefono = @telefono, Correo = @correo, Activo = @activo WHERE IdCliente = @id";
            cmd.Parameters.AddWithValue("@nombre", c.Nombre);
            cmd.Parameters.AddWithValue("@cedula", c.Cedula);
            cmd.Parameters.AddWithValue("@telefono", c.Telefono);
            cmd.Parameters.AddWithValue("@correo", c.Correo);
            cmd.Parameters.AddWithValue("@activo", c.Activo);
            cmd.Parameters.AddWithValue("@id", c.IdCliente);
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
                            entrada.Modulo = "Clientes";
                            entrada.Accion = "Actualizar";
                            entrada.Descripcion = "Cliente actualizado. ID: " + c.IdCliente;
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
            cmd.CommandText = "UPDATE Clientes SET Activo = 0 WHERE IdCliente = @id AND Activo = 1";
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
                            entrada.Modulo = "Clientes";
                            entrada.Accion = "Desactivar";
                            entrada.Descripcion = "Cliente desactivado. ID: " + id;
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
