using System;
using System.Data;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RefugiodelLector.Forms
{
    public partial class frmProveedores : Form
    {
        // Software IV - Persona 2: los proveedores se consumen por HTTP desde la API.
        private readonly ProveedorBD proveedorBD = new ProveedorBD();
        private int idProveedor = 0;
        private bool ocupado;
        private string ultimoBusqueda = "";

        public frmProveedores()
        {
            InitializeComponent();
            LimpiarCampos();
        }

        // Se cargan los datos al abrir la pantalla.
        private async void frmProveedores_Load(object sender, EventArgs e)
        { await Ejecutar(CargarProveedores); }

        private async Task CargarProveedores()
        {
            DataTable tabla = await proveedorBD.ListarAsync(txtBuscar.Text.Trim());
            if (IsDisposed) return;
            ultimoBusqueda = txtBuscar.Text.Trim(); // Se anota con qué texto se consultó.
            dgvProveedores.DataSource = tabla;
            LimpiarCampos();
        }

        // Evita dobles clics y consultas simultáneas; los mensajes salen desde la API.
        private async Task Ejecutar(Func<Task> accion)
        {
            if (ocupado || IsDisposed) return;
            ocupado = true;
            // El cuadro de búsqueda NO se deshabilita: al apagarlo perdía el foco y había que
            // volver a hacer clic en cada letra.
            grpDatos.Enabled = false; dgvProveedores.Enabled = false;
            try { await accion(); }
            catch (ExcepcionApi ex) { if (!IsDisposed) MessageBox.Show(MensajeDe(ex), "Proveedores"); }
            catch (InvalidOperationException ex) { if (!IsDisposed) MessageBox.Show(ex.Message, "Proveedores"); }
            finally
            {
                ocupado = false;
                if (!IsDisposed)
                {
                    grpDatos.Enabled = true; dgvProveedores.Enabled = true;
                }
            }
        }

        // Mensajes propios del módulo para los códigos que la API devuelve con texto genérico.
        private static string MensajeDe(ExcepcionApi ex)
        {
            if (ex.Codigo == 404) return "El registro ya no existe. Actualice el listado.";
            if (ex.Codigo == 409) return "Ya existe un proveedor con ese nombre. Si es el mismo, actualícelo en lugar de crearlo.";
            return ex.Message;
        }

        // Se limpian los campos y se restablecen los botones.
        private void LimpiarCampos()
        {
            idProveedor = 0;
            txtNombre.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();
            txtDireccion.Clear();
            dgvProveedores.ClearSelection();
            btnGuardar.Enabled = true;
            btnEditar.Enabled = false;
            btnEliminar.Enabled = false;
        }

        // Se pasan los datos de los campos al objeto.
        private Proveedor LeerFormulario()
        {
            Proveedor p = new Proveedor();
            p.IdProveedor = idProveedor;
            p.Nombre = txtNombre.Text.Trim();
            p.Telefono = txtTelefono.Text.Trim();
            p.Correo = txtCorreo.Text.Trim();
            p.Direccion = txtDireccion.Text.Trim();
            return p;
        }

        // Se validan los campos antes de guardar.
        private bool ValidarCampos()
        {
            if (txtNombre.Text.Trim() == "")
            {
                MessageBox.Show("Escriba el nombre del proveedor.");
                txtNombre.Focus();
                return false;
            }
            if (txtNombre.Text.Trim().Length > 100 || txtTelefono.Text.Trim().Length > 20 ||
                txtCorreo.Text.Trim().Length > 100 || txtDireccion.Text.Trim().Length > 150)
            {
                MessageBox.Show("Máximos: nombre 100, teléfono 20, correo 100 y dirección 150 caracteres.");
                return false;
            }

            string telefono = txtTelefono.Text.Trim();
            int digitos = 0;
            foreach (char caracter in telefono)
            {
                if (caracter >= '0' && caracter <= '9') digitos++;
                else if (caracter != ' ' && caracter != '-' && caracter != '+' &&
                    caracter != '(' && caracter != ')')
                {
                    MessageBox.Show("El teléfono admite números, espacios, guiones, + y paréntesis.");
                    txtTelefono.Focus();
                    return false;
                }
            }
            if (telefono != "" && (digitos < 7 || digitos > 15))
            {
                MessageBox.Show("El teléfono debe contener entre 7 y 15 dígitos.");
                txtTelefono.Focus();
                return false;
            }

            string correo = txtCorreo.Text.Trim();
            int arroba = correo.IndexOf('@');
            int punto = correo.LastIndexOf('.');
            if (correo != "" && (arroba <= 0 || arroba != correo.LastIndexOf('@') ||
                punto <= arroba + 1 || punto == correo.Length - 1 || correo.Contains(" ") ||
                correo.Contains("\t") || correo.Contains("\r") || correo.Contains("\n")))
            {
                MessageBox.Show("Escriba un correo con formato nombre@dominio.com o deje el campo vacío.");
                txtCorreo.Focus();
                return false;
            }
            return true;
        }

        // Se validan los datos y se envía POST /proveedores a la API.
        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;
            await Ejecutar(async () =>
            {
                await proveedorBD.InsertarAsync(LeerFormulario());
                if (!IsDisposed) { MessageBox.Show("Proveedor guardado."); await CargarProveedores(); }
            });
        }

        // Se carga el registro seleccionado para editarlo.
        private void dgvProveedores_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (ocupado || e.RowIndex < 0 || dgvProveedores.Rows[e.RowIndex].DataBoundItem == null) return; // Se ignora el clic en el encabezado de la tabla.
            DataRowView fila = (DataRowView)dgvProveedores.Rows[e.RowIndex].DataBoundItem;
            idProveedor = Convert.ToInt32(fila["IdProveedor"]); // Se guarda el ID de la fila seleccionada.
            txtNombre.Text = Convert.ToString(fila["Nombre"]);
            txtTelefono.Text = Convert.ToString(fila["Telefono"]);
            txtCorreo.Text = Convert.ToString(fila["Correo"]);
            txtDireccion.Text = Convert.ToString(fila["Direccion"]);
            btnGuardar.Enabled = false;
            btnEditar.Enabled = true;
            btnEliminar.Enabled = true;
        }

        // Se guardan los cambios del registro seleccionado con PUT /proveedores/{id}.
        private async void btnEditar_Click(object sender, EventArgs e)
        {
            if (idProveedor == 0 || !ValidarCampos()) return;
            await Ejecutar(async () =>
            {
                await proveedorBD.ActualizarAsync(LeerFormulario());
                if (!IsDisposed) { MessageBox.Show("Proveedor actualizado."); await CargarProveedores(); }
            });
        }

        // Se pide confirmación antes de eliminar: la API hace el DELETE físico.
        private async void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idProveedor == 0) return;
            DialogResult respuesta = MessageBox.Show("¿Eliminar el proveedor seleccionado?",
                "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta != DialogResult.Yes) return;
            await Ejecutar(async () =>
            {
                try { await proveedorBD.EliminarAsync(idProveedor); }
                catch (ExcepcionApi ex) when (ex.Codigo == 400) // Tiene productos asociados.
                {
                    if (!IsDisposed) MessageBox.Show("No puede eliminar este proveedor porque tiene productos asociados.", "Proveedores");
                    return;
                }
                if (!IsDisposed) { MessageBox.Show("Proveedor eliminado."); await CargarProveedores(); }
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
            await Ejecutar(CargarProveedores);
        }
    }
}
