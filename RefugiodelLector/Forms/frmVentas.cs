using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace RefugiodelLector.Forms
{
    public partial class frmVentas : Form
    {
        private readonly VentaBD ventaBD = new VentaBD();
        private Venta venta = new Venta();

        public frmVentas()
        {
            InitializeComponent();
        }

        // Se cargan los datos al abrir la pantalla.
        private void frmVentas_Load(object sender, EventArgs e)
        {
            try
            {
                DataTable clientes = ventaBD.ListarClientes();
                clientes.Rows.InsertAt(clientes.NewRow(), 0);
                clientes.Rows[0]["IdCliente"] = 0;
                clientes.Rows[0]["Nombre"] = "Cliente ocasional";
                cmbCliente.DataSource = clientes;
                CargarProductos();
            }
            catch (SqlException)
            {
                MessageBox.Show("No se pudieron cargar los datos de Ventas.");
            }
        }

        // Se cargan los datos en la pantalla.
        private void CargarProductos()
        {
            cmbProducto.DataSource = ventaBD.ListarProductos();
            cmbProducto.SelectedIndex = -1;
        }

        // Se valida la cantidad y el descuento antes de agregar al carrito.
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            DataRowView producto = cmbProducto.SelectedItem as DataRowView; // Se obtiene la fila del producto seleccionado, con su ID, precio, impuesto y stock.
            if (producto == null)
            {
                MessageBox.Show("Seleccione un producto.");
                return;
            }

            DetalleVenta detalle = new DetalleVenta();
            detalle.IdProducto = Convert.ToInt32(producto["IdProducto"]);
            detalle.Producto = Convert.ToString(producto["Producto"]);
            detalle.Cantidad = (int)nudCantidad.Value;
            detalle.PrecioUnitario = Convert.ToDecimal(producto["PrecioVenta"]);
            detalle.Descuento = nudDescuento.Value;
            detalle.TasaImpuestoAplicada = Convert.ToDecimal(producto["TasaImpuesto"]);

            long cantidad = detalle.Cantidad;
            // Se cuentan también las unidades del mismo producto que ya están en el carrito.
            foreach (DetalleVenta linea in venta.Detalles)
                if (linea.IdProducto == detalle.IdProducto)
                    cantidad += linea.Cantidad;

            if (cantidad > Convert.ToInt32(producto["Stock"]))
            {
                long disponible = Math.Max(0L, Convert.ToInt32(producto["Stock"]) - (cantidad - detalle.Cantidad)); // Stock que queda por agregar, descontando lo que ya está en el carrito.
                MessageBox.Show("Stock insuficiente. Disponible: " + disponible,
                    "Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (detalle.Subtotal < 0)
            {
                MessageBox.Show("El descuento supera el precio total.");
                return;
            }

            venta.Detalles.Add(detalle); // Se agrega el artículo a la lista en memoria; la venta todavía no se guarda en SQL.
            dgvDetalle.Rows.Add(detalle.Producto, detalle.Cantidad, detalle.PrecioUnitario.ToString("N2"),
                detalle.Descuento.ToString("N2"), detalle.Subtotal.ToString("N2"),
                detalle.Impuesto.ToString("N2"), detalle.Total.ToString("N2"));
            lblTotal.Text = string.Format("Subtotal: ${0:N2}   ITBMS: ${1:N2}   Total: ${2:N2}",
                venta.Subtotal, venta.ImpuestoTotal, venta.Total);
            nudCantidad.Value = 1;
            nudDescuento.Value = 0;
            btnRegistrar.Enabled = true;
        }

        // Se asignan el cliente y el vendedor y se registra la venta.
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (!Sesion.IdUsuarioActual.HasValue || cmbCliente.SelectedValue == null) // HasValue indica si el ID tiene un número en lugar de null.
            {
                MessageBox.Show("Se necesita una sesión activa y un cliente seleccionado.");
                return;
            }
            int idCliente = Convert.ToInt32(cmbCliente.SelectedValue);
            venta.IdCliente = idCliente == 0 ? (int?)null : idCliente; // Si el cliente vale 0, se guarda null; de lo contrario, se usa su ID.
            venta.IdUsuario = Sesion.IdUsuarioActual.Value; // Se asigna el ID del vendedor conectado a la venta.

            string numero;
            try
            {
                numero = ventaBD.Registrar(venta);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }
            catch (SqlException)
            {
                MessageBox.Show("No se pudo confirmar la venta. Revisa el historial antes de intentar otra vez.");
                return;
            }

            LimpiarVenta();
            MessageBox.Show("Factura registrada: " + numero);
            ActualizarProductos();
        }

        // Se vacía el carrito y se vuelven a cargar los productos.
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            if (venta.Detalles.Count > 0 && MessageBox.Show("¿Vaciar el carrito?", "Cancelar venta",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            LimpiarVenta();
            ActualizarProductos();
        }

        // Se limpia el carrito para una venta nueva.
        private void LimpiarVenta()
        {
            venta = new Venta();
            dgvDetalle.Rows.Clear();
            lblTotal.Text = "Subtotal: $0.00   ITBMS: $0.00   Total: $0.00";
            btnRegistrar.Enabled = false;
            if (cmbCliente.Items.Count > 0)
                cmbCliente.SelectedIndex = 0;
            cmbProducto.SelectedIndex = -1;
            nudCantidad.Value = 1;
            nudDescuento.Value = 0;
        }

        // Se actualizan los productos; si falla la consulta, se muestra un aviso.
        private void ActualizarProductos()
        {
            try { CargarProductos(); }
            catch (SqlException)
            {
                cmbProducto.DataSource = null;
                MessageBox.Show("No se pudo actualizar la lista de productos.");
            }
        }

        // Se carga el historial o reporte al cambiar de pestaña.
        private void tabVentas_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (tabVentas.SelectedTab == tabHistorial)
                    dgvHistorial.DataSource = ventaBD.ListarHistorial();
                else if (tabVentas.SelectedTab == tabReportes)
                    dgvReporte.DataSource = ventaBD.ListarReporteProductos();
            }
            catch (SqlException) { MessageBox.Show("No se pudo cargar la consulta de Ventas."); }
        }
    }
}
