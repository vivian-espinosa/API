using System;
using System.Data;
using System.Data.SqlClient;

namespace RefugiodelLector
{
    public class UsuarioBD : ConexionBD
    {
        // Se consultan los registros según los filtros.
        public DataTable Listar()
        {
            Sesion.VerificarAdministrador();
            cmd.Parameters.Clear(); // Se borran los parámetros anteriores para no mezclarlos con esta consulta.
            cmd.CommandText = "SELECT IdUsuario, NombreCompleto, NombreUsuario, Rol, Activo, " +
                "CASE WHEN Activo = 1 THEN 'Activo' ELSE 'Inactivo' END AS Estado " +
                "FROM Usuarios ORDER BY IdUsuario ASC";
            DataSet ds = new DataSet();
            using (SqlDataAdapter da = new SqlDataAdapter(cmd)) // El adaptador ejecuta la consulta y permite cargar sus resultados en una tabla.
            {
                da.Fill(ds);
            }
            return ds.Tables[0]; // Se devuelve la primera tabla del DataSet.
        }

        // Se guarda el registro nuevo y se anota en la bitácora.
        public bool Insertar(Usuario u)
        {
            Sesion.VerificarAdministrador();
            byte[] sal;
            byte[] hash = Seguridad.CrearHash(u.Contrasena, out sal); // Se lee el hash guardado como un arreglo de bytes.
            cmd.Parameters.Clear();
            cmd.CommandText = "INSERT INTO Usuarios (NombreCompleto, NombreUsuario, " +
                "ContrasenaHash, Sal, Iteraciones, Rol, Activo) " +
                "VALUES (@nombre, @usuario, @hash, @sal, 100000, @rol, @activo)";
            cmd.Parameters.AddWithValue("@nombre", u.NombreCompleto); // El parámetro recibe el valor por separado, sin pegarlo al texto SQL.
            cmd.Parameters.AddWithValue("@usuario", u.NombreUsuario);
            cmd.Parameters.Add("@hash", SqlDbType.VarBinary, 32).Value = hash;
            cmd.Parameters.Add("@sal", SqlDbType.VarBinary, 16).Value = sal;
            cmd.Parameters.AddWithValue("@rol", u.Rol);
            cmd.Parameters.AddWithValue("@activo", u.Activo);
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
                            entrada.Modulo = "Usuarios";
                            entrada.Accion = "Insertar";
                            entrada.Descripcion = "Usuario creado: " + u.NombreUsuario;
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
        public bool Actualizar(Usuario u)
        {
            Sesion.VerificarAdministrador();
            if (u.IdUsuario == Sesion.IdUsuarioActual && (!u.Activo || u.Rol != "Administrador"))
                throw new InvalidOperationException("No puede desactivar su cuenta ni quitarse el rol de administrador.");
            cmd.Parameters.Clear();
            cmd.CommandText = "UPDATE Usuarios SET NombreCompleto = @nombre, " +
                "NombreUsuario = @usuario, Rol = @rol, Activo = @activo";

            if (u.Contrasena != "")
            {
                byte[] sal;
                byte[] hash = Seguridad.CrearHash(u.Contrasena, out sal);
                cmd.CommandText += ", ContrasenaHash = @hash, Sal = @sal, Iteraciones = 100000";
                cmd.Parameters.Add("@hash", SqlDbType.VarBinary, 32).Value = hash;
                cmd.Parameters.Add("@sal", SqlDbType.VarBinary, 16).Value = sal;
            }
            cmd.CommandText += " WHERE IdUsuario = @id";
            cmd.Parameters.AddWithValue("@nombre", u.NombreCompleto);
            cmd.Parameters.AddWithValue("@usuario", u.NombreUsuario);
            cmd.Parameters.AddWithValue("@rol", u.Rol);
            cmd.Parameters.AddWithValue("@activo", u.Activo);
            cmd.Parameters.AddWithValue("@id", u.IdUsuario);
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
                            entrada.Modulo = "Usuarios";
                            entrada.Accion = "Actualizar";
                            entrada.Descripcion = "Usuario actualizado. ID: " + u.IdUsuario;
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
            Sesion.VerificarAdministrador();
            if (id == Sesion.IdUsuarioActual)
                throw new InvalidOperationException("No puede desactivar la cuenta con la que inició sesión.");
            cmd.Parameters.Clear();
            cmd.CommandText = "UPDATE Usuarios SET Activo = 0 WHERE IdUsuario = @id AND Activo = 1";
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
                            entrada.Modulo = "Usuarios";
                            entrada.Accion = "Desactivar";
                            entrada.Descripcion = "Usuario desactivado. ID: " + id;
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

        // Se busca la cuenta activa y se comprueba la contraseña.
        public Usuario ValidarUsuario(string usuario, string contrasena)
        {
            cmd.Parameters.Clear();
            cmd.CommandText = "SELECT IdUsuario, NombreCompleto, NombreUsuario, Rol, " +
                "ContrasenaHash, Sal, Iteraciones FROM Usuarios " +
                "WHERE NombreUsuario = @usuario AND Activo = 1";
            cmd.Parameters.AddWithValue("@usuario", usuario);
            try
            {
                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader()) // Se abre el lector para recorrer el resultado de la consulta.
                {
                    if (!dr.Read()) return null; // Si no se encontró la cuenta, se devuelve null.
                    byte[] hash = (byte[])dr["ContrasenaHash"];
                    byte[] sal = (byte[])dr["Sal"]; // Se lee la sal guardada para comprobar la contraseña con el mismo dato aleatorio.
                    int iteraciones = Convert.ToInt32(dr["Iteraciones"]);
                    if (!Seguridad.ComprobarContrasena(contrasena, sal, iteraciones, hash)) return null;
                    Usuario u = new Usuario();
                    u.IdUsuario = Convert.ToInt32(dr["IdUsuario"]);
                    u.NombreCompleto = dr["NombreCompleto"].ToString();
                    u.NombreUsuario = dr["NombreUsuario"].ToString();
                    u.Rol = dr["Rol"].ToString();
                    u.Activo = true;
                    return u;
                }
            }
            finally { con.Close(); }
        }

        // Se consulta si la cuenta está activa y es administradora.
        public bool EsAdministrador(int? id)
        {
            cmd.Parameters.Clear();
            cmd.CommandText = "SELECT COUNT(*) FROM Usuarios WHERE IdUsuario = @id " +
                "AND Activo = 1 AND Rol = 'Administrador'";
            cmd.Parameters.AddWithValue("@id", (object)id ?? DBNull.Value); // DBNull.Value representa un NULL para SQL Server.
            try
            {
                con.Open();
                return (int)cmd.ExecuteScalar() > 0; // ExecuteScalar devuelve un solo valor: la primera columna de la primera fila.
            }
            finally { con.Close(); }
        }
    }
}

