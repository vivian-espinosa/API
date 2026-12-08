using System.Text.Json.Serialization;
namespace RefugioApi;
public class Producto
{
    public int IdProducto { get; set; }
    [JsonRequired]
    public string Codigo { get; set; } = "";
    [JsonRequired]
    public string Nombre { get; set; } = "";
    public string? Descripcion { get; set; }
    [JsonRequired]
    public string TipoProducto { get; set; } = "";
    [JsonRequired]
    public decimal PrecioVenta { get; set; }
    [JsonRequired]
    public int Stock { get; set; }
    [JsonRequired]
    public int IdCategoria { get; set; }
    [JsonRequired]
    public int IdProveedor { get; set; }
    [JsonRequired]
    public bool EsSujetoImpuesto { get; set; }
    [JsonRequired]
    public decimal TasaImpuesto { get; set; }
    public string? RutaImagen { get; set; }
    public bool Activo { get; set; } = true;
}
public class InicioSesion
{
    public string NombreUsuario { get; set; } = "";
    public string Contrasena { get; set; } = "";
}
public record UsuarioSesion(int IdUsuario, string NombreCompleto, string Rol);
public record SesionApi(int IdUsuario, DateTimeOffset Vence);
