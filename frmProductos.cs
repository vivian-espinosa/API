using System.Windows.Forms;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;

namespace RefugiodelLector.Forms
{
    public partial class frmProductos : Form
    {
        private ProductoBD productoBD = new ProductoBD();
        private CategoriaBD categoriaBD = new CategoriaBD();
        private ProveedorBD proveedorBD = new ProveedorBD();
        private int idProducto = 0;
        private string rutaImagen = ""; // Ruta que se guarda en la base de datos.
        private string imagenSeleccionada = ""; // Archivo elegido, pendiente de copiar al guardar.

        public frmProductos()
        {
            InitializeComponent();
            LimpiarCampos();
        }

        // Se cargan los datos al abrir la pantalla.
        private void frmProductos_Load(object sender, EventArgs e)
        {
            try
            {
                cmbCategoria.DataSource = categoriaBD.Listar("");
                cmbProveedor.DataSource = proveedorBD.Listar("");
                CargarProductos();
            }
            catch (SqlException ex) { MostrarError(ex); }
        }

        // Se cargan los datos en la pantalla.
        private void CargarProductos()
        {
            try
            {
                dgvProductos.DataSource = productoBD.Listar(txtBuscar.Text.Trim());
                LimpiarCampos();
            }
            catch (SqlException ex) { MostrarError(ex); }
        }

        // Se limpian los campos y se restablecen los botones.
        private void LimpiarCampos()
        {
            idProducto = 0;
            rutaImagen = "";
            imagenSeleccionada = "";
            MostrarImagen("");
            txtCodigo.Clear();
            txtNombre.Clear();
            cmbTipo.SelectedIndex = -1;
            cmbCategoria.SelectedIndex = -1;
            cmbProveedor.SelectedIndex = -1;
            nudPrecio.Value = 0;
            nudStock.Value = 0;
            chkImpuesto.Checked = false;
            nudTasa.Value = 0;
            nudTasa.Enabled = false;
            dgvProductos.ClearSelection();
            btnGuardar.Enabled = true;
            btnEditar.Enabled = false;
            btnDesactivar.Enabled = false;
        }

        private void chkImpuesto_CheckedChanged(object sender, EventArgs e)
        {
            nudTasa.Enabled = chkImpuesto.Checked;
            if (!chkImpuesto.Checked) nudTasa.Value = 0;
        }

        // Se pasan los datos de los campos al objeto.
        private Producto LeerFormulario()
        {
            Producto p = new Producto();
            p.IdProducto = idProducto;
            p.Codigo = txtCodigo.Text.Trim();
            p.Nombre = txtNombre.Text.Trim();
            p.TipoProducto = cmbTipo.SelectedItem.ToString();
            p.PrecioVenta = nudPrecio.Value;
            p.Stock = (int)nudStock.Value;
            p.IdCategoria = Convert.ToInt32(cmbCategoria.SelectedValue);
            p.IdProveedor = Convert.ToInt32(cmbProveedor.SelectedValue);
            p.EsSujetoImpuesto = chkImpuesto.Checked;
            p.TasaImpuesto = nudTasa.Value;
            p.RutaImagen = rutaImagen;
            return p;
        }

        // En Visual Studio, la API y WinForms comparten la carpeta Imagenes del proyecto.
        // Si se distribuye solo el ejecutable, se conserva la carpeta local de siempre.
        private string CarpetaImagenes()
        {
            string proyecto = Path.GetFullPath(Path.Combine(Application.StartupPath, "..", ".."));
            if (File.Exists(Path.Combine(proyecto, "RefugiodelLector.csproj")))
                return Path.Combine(proyecto, "Imagenes");
            return Path.Combine(Application.StartupPath, "Imagenes");
        }

        // Se muestra una copia de la imagen para no dejar bloqueado el archivo.
        private bool MostrarImagen(string ruta)
        {
            if (picProducto.Image != null)
            {
                Image anterior = picProducto.Image;
                picProducto.Image = null;
                anterior.Dispose();
            }
            lblImagenEstado.Text = "Sin imagen";
            if (string.IsNullOrWhiteSpace(ruta)) return false;
            try
            {
                string archivo = Path.IsPathRooted(ruta) ? ruta : Path.Combine(CarpetaImagenes(), Path.GetFileName(ruta));
                if (!Path.IsPathRooted(ruta) && !File.Exists(archivo)) archivo = Path.Combine(Application.StartupPath, ruta);
                if (!File.Exists(archivo)) // Si el archivo se movió, el producto se puede seguir editando.
                {
                    lblImagenEstado.Text = "No se encontró la imagen.";
                    return false;
                }
                using (Image original = Image.FromFile(archivo))
                    picProducto.Image = new Bitmap(original); // La copia permite cerrar el archivo original.
                lblImagenEstado.Text = "Imagen del producto";
                return true;
            }
            catch (Exception)
            {
                lblImagenEstado.Text = "No se pudo abrir la imagen.";
                return false;
            }
        }

        private void btnCargarImagen_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialogo = new OpenFileDialog())
            {
                dialogo.Title = "Seleccionar imagen del producto";
                dialogo.Filter = "Imágenes|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                if (dialogo.ShowDialog() != DialogResult.OK) return;
                if (MostrarImagen(dialogo.FileName))
                    imagenSeleccionada = dialogo.FileName; // La imagen se copia al pulsar Guardar o Editar.
                else
                {
                    MostrarImagen(imagenSeleccionada == "" ? rutaImagen : imagenSeleccionada);
                    MessageBox.Show("No se pudo abrir esa imagen. Seleccione otra.");
                }
            }
        }

        // Se guarda una copia en la carpeta compartida y se conserva una ruta relativa.
        private bool GuardarImagen()
        {
            if (imagenSeleccionada == "") return true; // Al editar sin elegir otra, se conserva la imagen anterior.
            try
            {
                if (!File.Exists(imagenSeleccionada))
                {
                    MessageBox.Show("La imagen seleccionada ya no existe. Seleccione otra.");
                    return false;
                }
                string carpeta = CarpetaImagenes();
                Directory.CreateDirectory(carpeta); // Se crea la carpeta si todavía no existe.
                string nombre = Guid.NewGuid().ToString() + Path.GetExtension(imagenSeleccionada); // Nombre único.
                File.Copy(imagenSeleccionada, Path.Combine(carpeta, nombre));
                rutaImagen = Path.Combine("Imagenes", nombre);
                imagenSeleccionada = "";
                return true;
            }
            catch (Exception)
            {
                MessageBox.Show("No se pudo copiar la imagen. Revise el archivo y los permisos de la carpeta.");
                return false;
            }
        }

        // Se validan los campos antes de guardar.
        private bool ValidarCampos()
        {
            if (txtCodigo.Text.Trim() == "" || txtNombre.Text.Trim() == "")
            {
                MessageBox.Show("Complete el código y el nombre del producto.");
                return false;
            }
            if (txtCodigo.Text.Trim().Length > 20 || txtNombre.Text.Trim().Length > 100)
            {
                MessageBox.Show("El código admite 20 caracteres y el nombre 100.");
                return false;
            }
            if (cmbTipo.SelectedIndex < 0 || cmbCategoria.SelectedValue == null || cmbProveedor.SelectedValue == null)
            {
                MessageBox.Show("Seleccione tipo, categoría y proveedor. Si faltan opciones, créelas en su módulo.");
                return false;
            }
            if (nudPrecio.Value <= 0)
            {
                MessageBox.Show("El precio debe ser mayor que cero.");
                return false;
            }
            if (chkImpuesto.Checked && nudTasa.Value <= 0)
            {
                MessageBox.Show("Indique una tasa mayor que cero para un producto sujeto a impuesto.");
                return false;
            }
            return true;
        }

        // Se validan los datos y se llama al método para guardar.
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;
            if (!GuardarImagen()) return;
            try
            {
                if (productoBD.Insertar(LeerFormulario()))
                {
                    MessageBox.Show("Producto guardado.");
                    CargarProductos();
                }
            }
            catch (SqlException ex) { MostrarError(ex); }
            catch (InvalidOperationException ex) { MessageBox.Show(ex.Message); }
        }

        // Se carga el registro seleccionado para editarlo.
        private void dgvProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // Se ignora el clic en el encabezado de la tabla.
            DataRowView fila = (DataRowView)dgvProductos.Rows[e.RowIndex].DataBoundItem;
            idProducto = Convert.ToInt32(fila["IdProducto"]); // Se guarda el ID de la fila seleccionada.
            txtCodigo.Text = fila["Codigo"].ToString();
            txtNombre.Text = fila["Nombre"].ToString();
            cmbTipo.SelectedItem = fila["TipoProducto"].ToString();
            cmbCategoria.SelectedValue = Convert.ToInt32(fila["IdCategoria"]);
            cmbProveedor.SelectedValue = Convert.ToInt32(fila["IdProveedor"]);
            nudPrecio.Value = Convert.ToDecimal(fila["PrecioVenta"]);
            nudStock.Value = Convert.ToDecimal(fila["Stock"]);
            chkImpuesto.Checked = Convert.ToBoolean(fila["EsSujetoImpuesto"]);
            nudTasa.Value = Convert.ToDecimal(fila["TasaImpuesto"]);
            rutaImagen = Convert.ToString(fila["RutaImagen"]); // DBNull se convierte en texto vacío.
            imagenSeleccionada = "";
            MostrarImagen(rutaImagen);
            btnGuardar.Enabled = false;
            btnEditar.Enabled = true;
            btnDesactivar.Enabled = true;
        }

        // Se guardan los cambios del registro seleccionado.
        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (idProducto == 0 || !ValidarCampos()) return;
            if (!GuardarImagen()) return;
            try
            {
                if (productoBD.Actualizar(LeerFormulario())) MessageBox.Show("Producto actualizado.");
                else MessageBox.Show("El producto ya no existe o está inactivo.");
                CargarProductos();
            }
            catch (SqlException ex) { MostrarError(ex); }
            catch (InvalidOperationException ex) { MessageBox.Show(ex.Message); }
        }

        // Se pide confirmación antes de desactivar.
        private void btnDesactivar_Click(object sender, EventArgs e)
        {
            if (idProducto == 0) return;
            if (MessageBox.Show("¿Desactivar el producto? Dejará de aparecer en el listado.", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                if (productoBD.Desactivar(idProducto)) MessageBox.Show("Producto desactivado.");
                else MessageBox.Show("El producto ya estaba inactivo o ya no existe.");
                CargarProductos();
            }
            catch (SqlException ex) { MostrarError(ex); }
            catch (InvalidOperationException ex) { MessageBox.Show(ex.Message); }
        }

        // Se limpian los campos o filtros.
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            txtCodigo.Focus();
        }

        // Se actualiza la búsqueda al escribir.
        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            CargarProductos();
        }

        // Se muestra el mensaje del error de la base de datos.
        private void MostrarError(SqlException ex)
        {
            if (ex.Number == 2601 || ex.Number == 2627)
                MessageBox.Show("Ese código ya existe, incluso si el producto está inactivo.");
            else if (ex.Number == 547)
                MessageBox.Show("Revise categoría, proveedor, precio, stock y configuración de impuesto.");
            else MessageBox.Show("No se pudo completar la operación. Revise la conexión a la base de datos.");
        }
    }
}
