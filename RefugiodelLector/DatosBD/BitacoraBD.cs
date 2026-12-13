using System;
using System.Data;
using System.Data.SqlClient;

namespace RefugiodelLector
{
    public class BitacoraBD
    {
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

        // La consulta de escritorio se realiza por API. El método estático Registrar
        // se conserva temporalmente para los módulos que migrarán los compañeros.
        public async System.Threading.Tasks.Task<DataTable> ListarApi(DateTime? desde = null, DateTime? hasta = null, int usuario = 0, string modulo = "", string accion = "")
        {
            Sesion.VerificarAdministrador();
            string ruta = "bitacora?usuario=" + usuario + "&modulo=" + Uri.EscapeDataString(modulo) + "&accion=" + Uri.EscapeDataString(accion);
            if (desde.HasValue) ruta += "&desde=" + desde.Value.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
            if (hasta.HasValue) ruta += "&hasta=" + hasta.Value.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
            var lista = await ClienteApi.Peticion<FilaApi[]>(System.Net.Http.HttpMethod.Get, ruta);
            DataTable tabla = new DataTable();
            tabla.Columns.Add("IdBitacora", typeof(int)); tabla.Columns.Add("Fecha", typeof(DateTime));
            tabla.Columns.Add("IdUsuario", typeof(int)); tabla.Columns.Add("Usuario"); tabla.Columns.Add("Modulo"); tabla.Columns.Add("Accion"); tabla.Columns.Add("Descripcion");
            foreach (var f in lista)
                tabla.Rows.Add(f.idBitacora, DateTime.Parse(f.fecha, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.RoundtripKind), (object)f.idUsuario ?? DBNull.Value, f.nombreUsuario ?? "Sin sesión", f.modulo, f.accion, f.descripcion);
            return tabla;
        }
        public async System.Threading.Tasks.Task<FiltrosApi> ListarFiltros()
        {
            Sesion.VerificarAdministrador();
            return await ClienteApi.Peticion<FiltrosApi>(System.Net.Http.HttpMethod.Get, "bitacora/filtros");
        }
        public class FiltrosApi { public FilaApi[] modulos { get; set; } public FilaApi[] acciones { get; set; } }
        public class FilaApi
        {
            public int idBitacora { get; set; }
            public string fecha { get; set; }
            public int? idUsuario { get; set; }
            public string nombreUsuario { get; set; }
            public string modulo { get; set; }
            public string accion { get; set; }
            public string descripcion { get; set; }
        }
    }
}
