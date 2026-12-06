using Microsoft.Data.SqlClient;
namespace RefugioApi;
public class Conexion(IConfiguration configuracion)
{
    public SqlConnection CrearConexion()
    {
        var cadena = new SqlConnectionStringBuilder(configuracion.GetConnectionString("miBD"));
        cadena.ConnectTimeout = 5;
        cadena.ConnectRetryCount = 0;
        return new SqlConnection(cadena.ConnectionString);
    }
}
