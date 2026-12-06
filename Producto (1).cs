namespace RefugiodelLector
{
    // Aquí van los datos del producto y los ID de su categoría y proveedor.
    public class Producto
    {
        public int IdProducto { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string TipoProducto { get; set; }
        public decimal PrecioVenta { get; set; }
        public int Stock { get; set; }
        public int IdCategoria { get; set; }
        public int IdProveedor { get; set; }
        public bool EsSujetoImpuesto { get; set; }
        public decimal TasaImpuesto { get; set; }
        public bool Activo { get; set; }
        public string RutaImagen { get; set; }
    }
}
