using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RefugiodelLector.Forms
{
    public partial class frmCategorias : Form
    {
        // Software IV - Persona 2: las categorías se consumen por HTTP desde la API.
        private readonly CategoriaBD categoriaBD = new CategoriaBD();
        private int idCategoria = 0;
        private bool ocupado;
        private string ultimoBusqueda = "";

        public frmCategorias()
        {
            InitializeComponent();
            LimpiarCampos();
        }

        // Se cargan los datos al abrir la pantalla.
        private async void frmCategorias_Load(object sender, EventArgs e)
        { await Ejecutar(CargarCategorias); }

        private async Task CargarCategorias()
        {
            DataTable tabla = await categoriaBD.ListarAsync(txtBuscar.Text.Trim());
            if (IsDisposed) return;
            ultimoBusqueda = txtBuscar.Text.Trim(); // Se anota con qué texto se consultó.
            dgvCategorias.DataSource = tabla;
            LimpiarCampos();
        }

        // Evita dobles clics y consultas simultáneas; los mensajes salen desde la API.
        private async Task Ejecutar(Func<Task> accion)
        {
            if (ocupado || IsDisposed) return;
            ocupado = true;
            // El cuadro de búsqueda NO se deshabilita: al apagarlo perdía el foco y había que
            // volver a hacer clic en cada letra.
            grpDatos.Enabled = false; dgvCategorias.Enabled = false; btnReporte.Enabled = false;
            try { await accion(); }
            catch (ExcepcionApi ex) { if (!IsDisposed) MessageBox.Show(MensajeDe(ex), "Categorías"); }
            catch (InvalidOperationException ex) { if (!IsDisposed) MessageBox.Show(ex.Message, "Categorías"); }
            finally
            {
                ocupado = false;
                if (!IsDisposed)
                {
                    grpDatos.Enabled = true; dgvCategorias.Enabled = true; btnReporte.Enabled = true;
                }
            }
        }

        // Mensajes propios del módulo para los códigos que la API devuelve con texto genérico.
        private static string MensajeDe(ExcepcionApi ex)
        {
            if (ex.Codigo == 404) return "El registro ya no existe. Actualice el listado.";
            if (ex.Codigo == 409) return "Ya existe una categoría con ese nombre. Si es la misma, actualícela en lugar de crearla.";
            return ex.Message;
        }

        // Se limpian los campos y se restablecen los botones.
        private void LimpiarCampos()
        {
            idCategoria = 0;
            txtNombre.Clear();
            txtDescripcion.Clear();
            dgvCategorias.ClearSelection();
            btnGuardar.Enabled = true;
            btnEditar.Enabled = false;
            btnEliminar.Enabled = false;
        }

        // Se pasan los datos de los campos al objeto.
        private Categoria LeerFormulario()
        {
            Categoria c = new Categoria();
            c.IdCategoria = idCategoria;
            c.Nombre = txtNombre.Text.Trim();
            c.Descripcion = txtDescripcion.Text.Trim();
            return c;
        }

        // Se validan los campos antes de guardar.
        private bool ValidarCampos()
        {
            if (txtNombre.Text.Trim() == "")
            {
                MessageBox.Show("Escriba el nombre de la categoría.");
                txtNombre.Focus();
                return false;
            }
            if (txtNombre.Text.Trim().Length > 50 || txtDescripcion.Text.Trim().Length > 200)
            {
                MessageBox.Show("El nombre admite 50 caracteres y la descripción 200.");
                return false;
            }
            return true;
        }

        // Se validan los datos y se envía POST /categorias a la API.
        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;
            await Ejecutar(async () =>
            {
                await categoriaBD.InsertarAsync(LeerFormulario());
                if (!IsDisposed) { MessageBox.Show("Categoría guardada."); await CargarCategorias(); }
            });
        }

        // Se carga el registro seleccionado para editarlo.
        private void dgvCategorias_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (ocupado || e.RowIndex < 0 || dgvCategorias.Rows[e.RowIndex].DataBoundItem == null) return; // Se ignora el clic en el encabezado de la tabla.
            DataRowView fila = (DataRowView)dgvCategorias.Rows[e.RowIndex].DataBoundItem;
            idCategoria = Convert.ToInt32(fila["IdCategoria"]); // Se guarda el ID de la fila seleccionada.
            txtNombre.Text = Convert.ToString(fila["Nombre"]);
            txtDescripcion.Text = Convert.ToString(fila["Descripcion"]);
            btnGuardar.Enabled = false;
            btnEditar.Enabled = true;
            btnEliminar.Enabled = true;
        }

        // Se guardan los cambios del registro seleccionado con PUT /categorias/{id}.
        private async void btnEditar_Click(object sender, EventArgs e)
        {
            if (idCategoria == 0 || !ValidarCampos()) return;
            await Ejecutar(async () =>
            {
                await categoriaBD.ActualizarAsync(LeerFormulario());
                if (!IsDisposed) { MessageBox.Show("Categoría actualizada."); await CargarCategorias(); }
            });
        }

        // Se pide confirmación antes de eliminar: la API hace el DELETE físico.
        private async void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idCategoria == 0) return;
            DialogResult respuesta = MessageBox.Show("¿Eliminar la categoría seleccionada?",
                "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta != DialogResult.Yes) return;
            await Ejecutar(async () =>
            {
                try { await categoriaBD.EliminarAsync(idCategoria); }
                catch (ExcepcionApi ex) when (ex.Codigo == 400) // Tiene productos asociados.
                {
                    if (!IsDisposed) MessageBox.Show("No puede eliminar esta categoría porque tiene productos asociados.", "Categorías");
                    return;
                }
                if (!IsDisposed) { MessageBox.Show("Categoría eliminada."); await CargarCategorias(); }
            });
        }

        // Se limpian los campos o filtros.
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            txtNombre.Focus();
        }

        // Se actualiza la búsqueda al escribir: se espera a la consulta en curso y se usa
        // siempre el texto más reciente, sin apagar el cuadro (eso cortaba la escritura).
        private async void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            while (ocupado && !IsDisposed) await Task.Delay(60);
            if (IsDisposed || txtBuscar.Text.Trim() == ultimoBusqueda) return;
            await Ejecutar(CargarCategorias);
        }

        // Reporte exportable: catálogo de productos agrupado por categoría (CSV con punto y coma).
        private async void btnReporte_Click(object sender, EventArgs e)
        {
            await Ejecutar(ExportarCatalogo);
        }

        private async Task ExportarCatalogo()
        {
            DataTable categorias = await categoriaBD.ListarAsync("");
            ProveedorBD.ProveedorApi[] proveedores = await ClienteApi.Peticion<ProveedorBD.ProveedorApi[]>(HttpMethod.Get, "proveedores");
            ProductoApi[] productos = await ClienteApi.Peticion<ProductoApi[]>(HttpMethod.Get, "productos");
            if (IsDisposed) return;

            var nombresCategoria = new System.Collections.Generic.Dictionary<int, string>();
            foreach (DataRow f in categorias.Rows) nombresCategoria[Convert.ToInt32(f["IdCategoria"])] = Convert.ToString(f["Nombre"]);
            var nombresProveedor = new System.Collections.Generic.Dictionary<int, string>();
            foreach (var p in proveedores ?? new ProveedorBD.ProveedorApi[0]) nombresProveedor[p.idProveedor] = p.nombre;

            var filas = new System.Collections.Generic.List<string>();
            filas.Add("Categoría;Código;Producto;Tipo;Precio;Stock;Proveedor");
            foreach (DataRow categoria in categorias.Rows)
            {
                int idCat = Convert.ToInt32(categoria["IdCategoria"]);
                foreach (var p in productos ?? new ProductoApi[0])
                {
                    if (!p.activo || p.idCategoria != idCat) continue;
                    filas.Add(string.Join(";",
                        Convert.ToString(categoria["Nombre"]),
                        p.codigo ?? "",
                        p.nombre ?? "",
                        p.tipoProducto ?? "",
                        p.precioVenta.ToString("0.00", CultureInfo.InvariantCulture).Replace('.', ','),
                        p.stock,
                        nombresProveedor.ContainsKey(p.idProveedor) ? nombresProveedor[p.idProveedor] : ""));
                }
            }

            using (var dialogo = new SaveFileDialog { Filter = "CSV (*.csv)|*.csv", FileName = "Catalogo_por_categoria.csv", DefaultExt = "csv" })
            {
                if (dialogo.ShowDialog(this) != DialogResult.OK) return;
                File.WriteAllText(dialogo.FileName, string.Join("\r\n", filas) + "\r\n", new UTF8Encoding(true));
                int totalFilas = filas.Count - 1; // Sin contar el encabezado.
                MessageBox.Show("Reporte exportado correctamente. Se escribieron " + totalFilas + " productos.");
            }
        }

        // Forma de un producto tal como la devuelve GET /productos.
        private class ProductoApi
        {
            public int idProducto { get; set; }
            public string codigo { get; set; }
            public string nombre { get; set; }
            public string tipoProducto { get; set; }
            public decimal precioVenta { get; set; }
            public int stock { get; set; }
            public int idCategoria { get; set; }
            public int idProveedor { get; set; }
            public bool activo { get; set; }
        }
    }
}
