using System;

namespace RefugiodelLector
{
    // Este objeto representa un artículo del carrito y calcula sus importes.
    public class DetalleVenta
    {
        public int IdProducto { get; set; }
        public string Producto { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Descuento { get; set; }
        public decimal TasaImpuestoAplicada { get; set; }

        public decimal Subtotal { get { return PrecioUnitario * Cantidad - Descuento; } } // El descuento es un importe por línea y se resta antes del impuesto.
        public decimal Impuesto { get { return Math.Round(Subtotal * TasaImpuestoAplicada / 100, 2, MidpointRounding.AwayFromZero); } } // Se calcula el impuesto con dos decimales; un punto medio como 0.665 queda en 0.67.
        public decimal Total { get { return Subtotal + Impuesto; } }
    }
}
