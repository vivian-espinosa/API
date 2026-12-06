using System.Windows.Forms;
using System;
using System.Data.SqlClient;

namespace RefugiodelLector.Forms
{
    public partial class frmProveedores : Form
    {
        private ProveedorBD proveedorBD = new ProveedorBD();
        private int idProveedor = 0;

        public frmProveedores()
        {
            InitializeComponent();
            LimpiarCampos();
        }

        // Se cargan los datos al abrir la pantalla.
        private void frmProveedores_Load(object sender, EventArgs e)
        {
            CargarProveedores();
        }

        // Se cargan los datos en la pantalla.
        private void CargarProveedores()
        {
            try
            {
                dgvProveedores.DataSource = proveedorBD.Listar(txtBuscar.Text.Trim());
                LimpiarCampos();
            }
            catch (SqlException ex)
            {
                MostrarError(ex);
            }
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

        // Se validan los datos y se llama al método para guardar.
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;
            try
            {
                if (proveedorBD.Insertar(LeerFormulario()))
                {
                    MessageBox.Show("Proveedor guardado.");
                    CargarProveedores();
                }
            }
            catch (SqlException ex) { MostrarError(ex); }
            catch (InvalidOperationException ex) { MessageBox.Show(ex.Message); }
        }

        // Se carga el registro seleccionado para editarlo.
        private void dgvProveedores_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // Se ignora el clic en el encabezado de la tabla.
            DataGridViewRow fila = dgvProveedores.Rows[e.RowIndex];
            idProveedor = Convert.ToInt32(fila.Cells["Id"].Value); // Se guarda el ID de la fila seleccionada.
            txtNombre.Text = fila.Cells["Nombre"].Value.ToString();
            txtTelefono.Text = fila.Cells["Telefono"].Value.ToString();
            txtCorreo.Text = fila.Cells["Correo"].Value.ToString();
            txtDireccion.Text = fila.Cells["Direccion"].Value.ToString();
            btnGuardar.Enabled = false;
            btnEditar.Enabled = true;
            btnEliminar.Enabled = true;
        }

        // Se guardan los cambios del registro seleccionado.
        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (idProveedor == 0 || !ValidarCampos()) return;
            try
            {
                if (proveedorBD.Actualizar(LeerFormulario()))
                {
                    MessageBox.Show("Proveedor actualizado.");
                    CargarProveedores();
                }
                else MessageBox.Show("El proveedor ya no existe. Actualice el listado.");
            }
            catch (SqlException ex) { MostrarError(ex); }
            catch (InvalidOperationException ex) { MessageBox.Show(ex.Message); }
        }

        // Se pide confirmación antes de eliminar.
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idProveedor == 0) return;
            DialogResult respuesta = MessageBox.Show("¿Eliminar el proveedor seleccionado?",
                "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta != DialogResult.Yes) return;
            try
            {
                if (proveedorBD.Eliminar(idProveedor))
                {
                    MessageBox.Show("Proveedor eliminado.");
                    CargarProveedores();
                }
                else MessageBox.Show("El proveedor ya no existe. Actualice el listado.");
            }
            catch (SqlException ex) { MostrarError(ex); }
            catch (InvalidOperationException ex) { MessageBox.Show(ex.Message); }
        }

        // Se limpian los campos o filtros.
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            txtNombre.Focus();
        }

        // Se actualiza la búsqueda al escribir.
        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            CargarProveedores();
        }

        // Se muestra el mensaje del error de la base de datos.
        private void MostrarError(SqlException ex)
        {
            if (ex.Number == 547)
                MessageBox.Show("No puede eliminar este proveedor porque tiene productos asociados.");
            else
                MessageBox.Show("No se pudo completar la operación. Revise la conexión a la base de datos.");
        }
    }
}


