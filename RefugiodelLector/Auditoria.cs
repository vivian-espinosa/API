using System;
using System.Data.SqlClient;

namespace RefugiodelLector
{
    internal static class Auditoria
    {
        public static void Registrar(SqlConnection con, SqlTransaction transaccion, Bitacora b)
        {
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = con;
                cmd.Transaction = transaccion;
                cmd.CommandText = "INSERT INTO Bitacora (IdUsuario, Modulo, Accion, Descripcion) " +
                    "VALUES (@usuario, @modulo, @accion, @descripcion)";
                cmd.Parameters.AddWithValue("@usuario", (object)b.IdUsuario ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@modulo", b.Modulo);
                cmd.Parameters.AddWithValue("@accion", b.Accion);
                cmd.Parameters.AddWithValue("@descripcion", b.Descripcion);
                cmd.ExecuteNonQuery();
            }
        }
    }
}

