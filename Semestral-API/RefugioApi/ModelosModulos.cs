using System.Text.Json.Serialization;
namespace RefugioApi;

public class Categoria
{
    public int IdCategoria { get; set; }
    [JsonRequired] public string Nombre { get; set; } = "";
    public string? Descripcion { get; set; }
}

public class Proveedor
{
    public int IdProveedor { get; set; }
    [JsonRequired] public string Nombre { get; set; } = "";
    public string? Telefono { get; set; }
    public string? Correo { get; set; }
    public string? Direccion { get; set; }
}

public class Cliente
{
    public int IdCliente { get; set; }
    [JsonRequired] public string Nombre { get; set; } = "";
    [JsonRequired] public string Cedula { get; set; } = "";
    public string? Telefono { get; set; }
    public string? Correo { get; set; }
    public bool Activo { get; set; } = true;
}

public class UsuarioDatos
{
    public int IdUsuario { get; set; }
    [JsonRequired] public string NombreCompleto { get; set; } = "";
    [JsonRequired] public string NombreUsuario { get; set; } = "";
    public string? Contrasena { get; set; }
    [JsonRequired] public string Rol { get; set; } = "";
    public bool Activo { get; set; } = true;
}
public class VentaDatos
{
    public int? IdCliente { get; set; }
    [JsonRequired] public List<LineaVenta?> Detalles { get; set; } = new();
}
public class LineaVenta
{
    [JsonRequired] public int IdProducto { get; set; }
    [JsonRequired] public int Cantidad { get; set; }
    public decimal Descuento { get; set; }
}
