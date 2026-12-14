using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RefugiodelLector.Forms
{
    public partial class frmReposicion : Form
    {
        // Software IV - Persona 2: pantalla de reposición.
        // Agrupa los productos por proveedor y marca los que llegaron al stock mínimo
        // para sugerir qué conviene reponer. Los datos llegan por HTTP desde la API.
        private List<FilaRepo> filas = new List<FilaRepo>();
        private bool ocupado;

        public frmReposicion()
        {
            InitializeComponent();
        }

        // Se cargan proveedores, categorías y productos al abrir la pantalla.
        private async void frmReposicion_Load(object sender, EventArgs e)
        { await Ejecutar(CargarDatos); }

        private async Task CargarDatos()
        {
            ProveedorBD.ProveedorApi[] proveedores = await ClienteApi.Peticion<ProveedorBD.ProveedorApi[]>(HttpMethod.Get, "proveedores");
            CategoriaBD.CategoriaApi[] categorias = await ClienteApi.Peticion<CategoriaBD.CategoriaApi[]>(HttpMethod.Get, "categorias");
            ProductoApi[] productos = await ClienteApi.Peticion<ProductoApi[]>(HttpMethod.Get, "productos");
            if (IsDisposed) return;

            var nombresProveedor = new Dictionary<int, string>();
            foreach (var p in proveedores ?? new ProveedorBD.ProveedorApi[0])
                nombresProveedor[p.idProveedor] = p.nombre;
            var nombresCategoria = new Dictionary<int, string>();
            foreach (var c in categorias ?? new CategoriaBD.CategoriaApi[0])
                nombresCategoria[c.idCategoria] = c.nombre;

            filas = new List<FilaRepo>();
            foreach (var p in productos ?? new ProductoApi[0])
            {
                if (!p.activo) continue;
                filas.Add(new FilaRepo
                {
                    IdProveedor = p.idProveedor,
                    Proveedor = nombresProveedor.ContainsKey(p.idProveedor) ? nombresProveedor[p.idProveedor] : "(sin proveedor)",
                    Codigo = p.codigo ?? "",
                    Nombre = p.nombre ?? "",
                    Categoria = nombresCategoria.ContainsKey(p.idCategoria) ? nombresCategoria[p.idCategoria] : "",
                    Stock = p.stock
                });
            }
            // Se ordena por proveedor y luego por producto: así quedan agrupados en el listado.
            filas = filas
                .OrderBy(f => f.Proveedor, StringComparer.CurrentCultureIgnoreCase)
                .ThenBy(f => f.Nombre, StringComparer.CurrentCultureIgnoreCase)
                .ToList();

            string seleccion = cmbProveedor.SelectedIndex > 0 ? cmbProveedor.SelectedItem.ToString() : "";
            cmbProveedor.Items.Clear();
            cmbProveedor.Items.Add("Todos los proveedores");
            foreach (string nombre in filas.Select(f => f.Proveedor).Distinct())
                cmbProveedor.Items.Add(nombre);
            cmbProveedor.SelectedIndex = 0;
            if (seleccion != "" && cmbProveedor.Items.Contains(seleccion))
                cmbProveedor.SelectedItem = seleccion;
            Mostrar();
        }

        // Se arma el listado según el proveedor elegido y el stock mínimo.
        private void Mostrar()
        {
            if (IsDisposed) return;
            int umbral = (int)numUmbral.Value;
            string filtro = cmbProveedor.SelectedIndex > 0 ? cmbProveedor.SelectedItem.ToString() : "";
            DataTable tabla = new DataTable();
            tabla.Columns.Add("Proveedor");
            tabla.Columns.Add("Codigo");
            tabla.Columns.Add("Nombre");
            tabla.Columns.Add("Categoria");
            tabla.Columns.Add("Stock", typeof(int));
            tabla.Columns.Add("Accion");
            int reponer = 0;
            foreach (var f in filas)
            {
                if (filtro != "" && f.Proveedor != filtro) continue;
                bool urgente = f.Stock <= umbral;
                if (urgente) reponer++;
                tabla.Rows.Add(f.Proveedor, f.Codigo, f.Nombre, f.Categoria, f.Stock, urgente ? "Reponer" : "Suficiente");
            }
            dgvReposicion.DataSource = tabla;
            lblResumen.Text = "Productos en el listado: " + tabla.Rows.Count +
                "\r\nRequieren reposición: " + reponer +
                "\r\nCriterio: stock menor o igual a " + umbral + ".";
        }

        // Se colorean de rojo las filas que deben reponerse.
        private void dgvReposicion_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            // Se lee por DataRowView: buscar por nombre de columna ("Accion") lanzaba
            // ArgumentException porque en el DataGridView esa columna se llama "colAccion".
            DataRowView vista = dgvReposicion.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (vista != null && Convert.ToString(vista["Accion"]) == "Reponer")
                e.CellStyle.BackColor = Color.FromArgb(255, 232, 232);
        }

        private async Task Ejecutar(Func<Task> accion)
        {
            if (ocupado || IsDisposed) return;
            ocupado = true;
            grpFiltros.Enabled = false; dgvReposicion.Enabled = false;
            try { await accion(); }
            catch (ExcepcionApi ex) { if (!IsDisposed) MessageBox.Show(ex.Message, "Reposición"); }
            catch (InvalidOperationException ex) { if (!IsDisposed) MessageBox.Show(ex.Message, "Reposición"); }
            finally
            {
                ocupado = false;
                if (!IsDisposed) { grpFiltros.Enabled = true; dgvReposicion.Enabled = true; }
            }
        }

        // Se vuelve a consultar la API para ver el inventario actual.
        private async void btnActualizar_Click(object sender, EventArgs e)
        { await Ejecutar(CargarDatos); }

        // Se refresca el listado al cambiar el proveedor o el stock mínimo.
        private void cmbProveedor_SelectedIndexChanged(object sender, EventArgs e) { Mostrar(); }
        private void numUmbral_ValueChanged(object sender, EventArgs e) { Mostrar(); }

        // Reporte exportable: lo que se ve en pantalla, agrupado por proveedor.
        private async void btnExportar_Click(object sender, EventArgs e)
        {
            await Ejecutar(async () =>
            {
                if (IsDisposed || filas.Count == 0) return;
                int umbral = (int)numUmbral.Value;
                string filtro = cmbProveedor.SelectedIndex > 0 ? cmbProveedor.SelectedItem.ToString() : "";
                var csv = new StringBuilder("Proveedor;Código;Producto;Categoría;Stock;Acción\r\n");
                foreach (var f in filas)
                {
                    if (filtro != "" && f.Proveedor != filtro) continue;
                    bool urgente = f.Stock <= umbral;
                    csv.AppendLine(string.Join(";", f.Proveedor, f.Codigo, f.Nombre, f.Categoria,
                        f.Stock, urgente ? "Reponer" : "Suficiente"));
                }
                using (var dialogo = new SaveFileDialog { Filter = "CSV (*.csv)|*.csv", FileName = "Reposicion_por_proveedor.csv", DefaultExt = "csv" })
                {
                    if (dialogo.ShowDialog(this) != DialogResult.OK) return;
                    File.WriteAllText(dialogo.FileName, csv.ToString(), new UTF8Encoding(true));
                    MessageBox.Show("Reporte de reposición exportado correctamente.");
                }
            });
        }

        // Fila del listado de reposición.
        private class FilaRepo
        {
            public int IdProveedor { get; set; }
            public string Proveedor { get; set; }
            public string Codigo { get; set; }
            public string Nombre { get; set; }
            public string Categoria { get; set; }
            public int Stock { get; set; }
        }

        // Forma de un producto tal como la devuelve GET /productos.
        private class ProductoApi
        {
            public int idProducto { get; set; }
            public string codigo { get; set; }
            public string nombre { get; set; }
            public decimal precioVenta { get; set; }
            public int stock { get; set; }
            public int idCategoria { get; set; }
            public int idProveedor { get; set; }
            public bool activo { get; set; }
        }
    }
}
