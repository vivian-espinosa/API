using System.Windows.Forms;
using System;
using System.Data;
using System.Data.SqlClient;

namespace RefugiodelLector.Forms
{
    public partial class frmClientes : Form
    {
        private ClienteBD clienteBD = new ClienteBD();
        private int idCliente = 0;

        public frmClientes()
        {
            InitializeComponent();
            LimpiarCampos();
        }

        // Se cargan los datos al abrir la pantalla.
        private void frmClientes_Load(object sender, EventArgs e)
        {
            CargarClientes();
        }

        // Se cargan los datos en la pantalla.
        private void CargarClientes()
        {
            try
            {
                dgvClientes.DataSource = clienteBD.Listar(txtBuscar.Text.Trim());
                LimpiarCampos();
            }
            catch (SqlException ex) { MostrarError(ex); }
        }

        // Se limpian los campos y se restablecen los botones.
        private void LimpiarCampos()
        {
            idCliente = 0;
            txtNombre.Clear();
            txtCedula.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();
            chkActivo.Checked = true;
            dgvClientes.ClearSelection();
            btnGuardar.Enabled = true;
            btnEditar.Enabled = false;
            btnDesactivar.Enabled = false;
        }

        // Se pasan los datos de los campos al objeto.
        private Cliente LeerFormulario()
        {
            Cliente c = new Cliente();
            c.IdCliente = idCliente;
            c.Nombre = txtNombre.Text.Trim();
            c.Cedula = txtCedula.Text.Trim();
            c.Telefono = txtTelefono.Text.Trim();
            c.Correo = txtCorreo.Text.Trim();
            c.Activo = chkActivo.Checked;
            return c;
        }

        // Se validan los campos antes de guardar.
        private bool ValidarCampos()
        {
            string nombre = txtNombre.Text.Trim();
            string cedula = txtCedula.Text.Trim();
            if (nombre == "" || cedula == "")
            {
                MessageBox.Show("Complete el nombre y la cédula del cliente.");
                return false;
            }
            if (nombre.Length > 100 || cedula.Length > 20 || txtTelefono.Text.Trim().Length > 20 ||
                txtCorreo.Text.Trim().Length > 100)
            {
                MessageBox.Show("Máximos: nombre y correo 100, cédula y teléfono 20 caracteres.");
                return false;
            }

            foreach (char caracter in nombre)
            {
                if (!char.IsLetter(caracter) && caracter != ' ' && caracter != '-' && caracter != '\'')
                {
                    MessageBox.Show("El nombre debe contener letras; puede incluir espacios, guiones y apóstrofes.");
                    txtNombre.Focus();
                    return false;
                }
            }
            string[] partes = cedula.Split('-');
            if (partes.Length != 3 || partes[0] == "" || partes[1] == "" || partes[2] == "" || cedula.Length < 5)
            {
                MessageBox.Show("Escriba la cédula en tres partes separadas por guiones, por ejemplo 8-123-456.");
                txtCedula.Focus();
                return false;
            }
            foreach (char caracter in cedula)
            {
                if (!char.IsLetterOrDigit(caracter) && caracter != '-')
                {
                    MessageBox.Show("La cédula admite letras, números y guiones.");
                    txtCedula.Focus();
                    return false;
                }
            }
            string telefono = txtTelefono.Text.Trim();
            int digitos = 0;
            foreach (char caracter in telefono)
            {
                if (caracter >= '0' && caracter <= '9') digitos++;
                else if (caracter != ' ' && caracter != '-' && caracter != '+' && caracter != '(' && caracter != ')')
                {
                    MessageBox.Show("El teléfono admite números, espacios, guiones, + y paréntesis.");
                    return false;
                }
            }
            if (telefono != "" && (digitos < 7 || digitos > 15))
            {
                MessageBox.Show("El teléfono debe contener entre 7 y 15 dígitos.");
                return false;
            }
            string correo = txtCorreo.Text.Trim();
            int arroba = correo.IndexOf('@');
            int punto = correo.LastIndexOf('.');
            if (correo != "" && (arroba <= 0 || arroba != correo.LastIndexOf('@') || punto <= arroba + 1 ||
                punto == correo.Length - 1 || correo.Contains(" ") || correo.Contains("\t") ||
                correo.Contains("\r") || correo.Contains("\n")))
            {
                MessageBox.Show("Escriba un correo con formato nombre@dominio.com o deje el campo vacío.");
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
                if (clienteBD.Insertar(LeerFormulario()))
                {
                    MessageBox.Show("Cliente guardado.");
                    CargarClientes();
                }
            }
            catch (SqlException ex) { MostrarError(ex); }
            catch (InvalidOperationException ex) { MessageBox.Show(ex.Message); }
        }

        // Se carga el registro seleccionado para editarlo.
        private void dgvClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // Se ignora el clic en el encabezado de la tabla.
            DataRowView fila = (DataRowView)dgvClientes.Rows[e.RowIndex].DataBoundItem;
            idCliente = Convert.ToInt32(fila["IdCliente"]); // Se guarda el ID de la fila seleccionada.
            txtNombre.Text = fila["Nombre"].ToString();
            txtCedula.Text = fila["Cedula"].ToString();
            txtTelefono.Text = fila["Telefono"].ToString();
            txtCorreo.Text = fila["Correo"].ToString();
            chkActivo.Checked = Convert.ToBoolean(fila["Activo"]);
            btnGuardar.Enabled = false;
            btnEditar.Enabled = true;
            btnDesactivar.Enabled = chkActivo.Checked;
        }

        // Se guardan los cambios del registro seleccionado.
        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (idCliente == 0 || !ValidarCampos()) return;
            try
            {
                if (clienteBD.Actualizar(LeerFormulario()))
                    MessageBox.Show("Cliente actualizado.");
                else MessageBox.Show("El cliente ya no existe.");
                CargarClientes();
            }
            catch (SqlException ex) { MostrarError(ex); }
            catch (InvalidOperationException ex) { MessageBox.Show(ex.Message); }
        }

        // Se pide confirmación antes de desactivar.
        private void btnDesactivar_Click(object sender, EventArgs e)
        {
            if (idCliente == 0) return;
            if (MessageBox.Show("¿Desactivar el cliente seleccionado?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                if (clienteBD.Desactivar(idCliente)) MessageBox.Show("Cliente desactivado.");
                else MessageBox.Show("El cliente ya estaba inactivo o ya no existe.");
                CargarClientes();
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
            CargarClientes();
        }

        // Se muestra el mensaje del error de la base de datos.
        private void MostrarError(SqlException ex)
        {
            if (ex.Number == 2601 || ex.Number == 2627)
                MessageBox.Show("Ya existe un cliente con esa cédula, incluso si está inactivo.");
            else if (ex.Number == 547)
                MessageBox.Show("Revise el nombre y el formato de cédula; no cumplen las reglas de la base de datos.");
            else MessageBox.Show("No se pudo completar la operación. Revise la conexión a la base de datos.");
        }
    }
}
