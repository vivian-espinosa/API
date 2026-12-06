using System.Collections.Generic;
using System.Linq;

namespace RefugiodelLector
{
    // Datos del cliente, vendedor y artículos de la venta.
    public class Venta
    {
        public int? IdCliente { get; set; } // int? permite un ID de cliente o null si es una venta ocasional.
        public int IdUsuario { get; set; }
        public List<DetalleVenta> Detalles { get; } = new List<DetalleVenta>(); // La lista contiene los artículos agregados al carrito.
        public decimal Subtotal { get { return Detalles.Sum(detalle => detalle.Subtotal); } } // Sum suma el subtotal de cada artículo; => indica qué valor se toma.
        public decimal ImpuestoTotal { get { return Detalles.Sum(detalle => detalle.Impuesto); } } // Se suman los impuestos de todos los artículos del carrito.
        public decimal Total { get { return Subtotal + ImpuestoTotal; } }
    }
}
