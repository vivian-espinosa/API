using System;
using System.Data;
using System.Data.SqlClient;

namespace RefugiodelLector
{
    public class CategoriaBD : ConexionBD
    {
        // Se consultan los registros según los filtros.
        public DataTable Listar(string buscar)
        {
            cmd.Parameters.Clear(); // Se borran los parámetros anteriores para no mezclarlos con esta consulta.
            cmd.CommandText = "SELECT IdCategoria, Nombre, Descripcion FROM Categorias " +
                "WHERE Nombre LIKE @buscar ORDER BY IdCategoria ASC";
            cmd.Parameters.AddWithValue("@buscar", "%" + buscar + "%"); // El parámetro recibe el valor por separado, sin pegarlo al texto SQL.
            DataSet ds = new DataSet();
            using (SqlDataAdapter da = new SqlDataAdapter(cmd)) // El adaptador ejecuta la consulta y permite cargar sus resultados en una tabla.
            {
                da.Fill(ds);
            }
            return ds.Tables[0]; // Se devuelve la primera tabla del DataSet.
        }

        // Se guarda el registro nuevo y se anota en la bitácora.
        public bool Insertar(Categoria c)
        {
            cmd.Parameters.Clear();
            cmd.CommandText = "INSERT INTO Categorias (Nombre, Descripcion) " +
                "VALUES (@nombre, @descripcion)";
            cmd.Parameters.AddWithValue("@nombre", c.Nombre);
            cmd.Parameters.AddWithValue("@descripcion", c.Descripcion);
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
                            entrada.Modulo = "Categorias";
                            entrada.Accion = "Insertar";
                            entrada.Descripcion = "Categoría creada: " + c.Nombre;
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
        public bool Actualizar(Categoria c)
        {
            cmd.Parameters.Clear();
            cmd.CommandText = "UPDATE Categorias SET Nombre = @nombre, " +
                "Descripcion = @descripcion WHERE IdCategoria = @id";
            cmd.Parameters.AddWithValue("@nombre", c.Nombre);
            cmd.Parameters.AddWithValue("@descripcion", c.Descripcion);
            cmd.Parameters.AddWithValue("@id", c.IdCategoria);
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
                            entrada.Modulo = "Categorias";
                            entrada.Accion = "Actualizar";
                            entrada.Descripcion = "Categoría actualizada. ID: " + c.IdCategoria;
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
            cmd.CommandText = "DELETE FROM Categorias WHERE IdCategoria = @id";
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
                            entrada.Modulo = "Categorias";
                            entrada.Accion = "Eliminar";
                            entrada.Descripcion = "Categoría eliminada. ID: " + id;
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
