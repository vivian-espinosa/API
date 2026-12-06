using System.Configuration;
using System.Data.SqlClient;

namespace RefugiodelLector
{
    public class ConexionBD
    {
        protected SqlConnection con;
        protected SqlCommand cmd;

        // Se lee miBD de App.config y se prepara la conexión.
        public ConexionBD()
        {
            string cadena = ConfigurationManager.ConnectionStrings["miBD"].ConnectionString; // Se busca la conexión miBD que está escrita en App.config.
            con = new SqlConnection(cadena);
            cmd = new SqlCommand();
            cmd.Connection = con;
        }
    }
}
