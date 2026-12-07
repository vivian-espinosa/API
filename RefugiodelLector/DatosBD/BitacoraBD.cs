using System;
using System.Data;
using System.Data.SqlClient;

namespace RefugiodelLector
{
    public class BitacoraBD : ConexionBD
    {
        // Se abre la conexión para registrar el evento en la bitácora.
        public void Registrar(Bitacora b)
        {
            try
            {
                con.Open();
                Registrar(con, null, b);
            }
            finally { con.Close(); }
        }

        // Se guarda la bitácora usando la misma transacción de la operación.
        public static void Registrar(SqlConnection con, SqlTransaction transaccion, Bitacora b)
        {
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = con;
                cmd.Transaction = transaccion; // Las instrucciones de cmd usarán esta misma transacción.
                cmd.CommandText = "INSERT INTO Bitacora (IdUsuario, Modulo, Accion, Descripcion) " +
                    "VALUES (@usuario, @modulo, @accion, @descripcion)";
                cmd.Parameters.AddWithValue("@usuario", (object)b.IdUsuario ?? DBNull.Value); // El parámetro recibe el valor por separado, sin pegarlo al texto SQL. DBNull.Value representa un NULL para SQL Server.
                cmd.Parameters.AddWithValue("@modulo", b.Modulo);
                cmd.Parameters.AddWithValue("@accion", b.Accion);
                cmd.Parameters.AddWithValue("@descripcion", b.Descripcion);
                cmd.ExecuteNonQuery(); // ExecuteNonQuery devuelve la cantidad de filas afectadas por el cambio.
            }
        }

        // Se consultan los registros según los filtros.
        public DataTable Listar(DateTime? desde, DateTime? hasta, int usuario, string modulo, string accion)
        {
            Sesion.VerificarAdministrador();
            cmd.Parameters.Clear(); // Se borran los parámetros anteriores para no mezclarlos con esta consulta.
            cmd.CommandText = "SELECT b.IdBitacora, b.Fecha, " +
                "COALESCE(u.NombreUsuario, 'Sin sesión') AS Usuario, b.Modulo, b.Accion, b.Descripcion " +
                "FROM Bitacora b LEFT JOIN Usuarios u ON u.IdUsuario = b.IdUsuario " +
                "WHERE (@desde IS NULL OR b.Fecha >= @desde) AND (@hasta IS NULL OR b.Fecha < @hasta) " +
                "AND (@usuario = 0 OR b.IdUsuario = @usuario OR (@usuario = -1 AND b.IdUsuario IS NULL)) " +
                "AND (@modulo = '' OR b.Modulo = @modulo) AND (@accion = '' OR b.Accion = @accion) " +
                "ORDER BY b.IdBitacora ASC";
            cmd.Parameters.Add("@desde", SqlDbType.DateTime2).Value = desde.HasValue ? (object)desde.Value.Date : DBNull.Value; // Si hay una fecha se usa su valor; si no, se envía NULL para omitir ese filtro.
            cmd.Parameters.Add("@hasta", SqlDbType.DateTime2).Value = hasta.HasValue ? (object)hasta.Value.Date.AddDays(1) : DBNull.Value; // Se usa el inicio del día siguiente para incluir todas las horas del día Hasta.
            cmd.Parameters.AddWithValue("@usuario", usuario);
            cmd.Parameters.AddWithValue("@modulo", modulo);
            cmd.Parameters.AddWithValue("@accion", accion);
            DataSet ds = new DataSet();
            using (SqlDataAdapter da = new SqlDataAdapter(cmd)) // El adaptador ejecuta la consulta y permite cargar sus resultados en una tabla.
            {
                da.Fill(ds);
            }
            return ds.Tables[0]; // Se devuelve la primera tabla del DataSet.
        }

        // Se cargan los módulos en el filtro de la bitácora.
        public DataTable ListarModulos()
        {
            Sesion.VerificarAdministrador();
            cmd.Parameters.Clear();
            cmd.CommandText = "SELECT DISTINCT Modulo FROM Bitacora ORDER BY Modulo";
            DataSet ds = new DataSet();
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                da.Fill(ds);
            }
            return ds.Tables[0];
        }

        // Se cargan las acciones en el filtro de la bitácora.
        public DataTable ListarAcciones()
        {
            Sesion.VerificarAdministrador();
            cmd.Parameters.Clear();
            cmd.CommandText = "SELECT DISTINCT Accion FROM Bitacora ORDER BY Accion";
            DataSet ds = new DataSet();
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                da.Fill(ds);
            }
            return ds.Tables[0];
        }
    }
}
