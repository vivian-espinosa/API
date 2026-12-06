using System.Windows.Forms;
using System;
using System.Data;
using System.Data.SqlClient;

namespace RefugiodelLector.Forms
{
    public partial class frmUsuarios : Form
    {
        private UsuarioBD usuarioBD = new UsuarioBD();
        private int idUsuario = 0;

        public frmUsuarios()
        {
            InitializeComponent();
            LimpiarCampos();
        }

        // Se cargan los datos al abrir la pantalla.
        private void frmUsuarios_Load(object sender, EventArgs e)
        {
            CargarUsuarios();
        }

        // Se cargan los datos en la pantalla.
        private void CargarUsuarios()
        {
            try
            {
                dgvUsuarios.DataSource = usuarioBD.Listar();
                LimpiarCampos();
            }
            catch (SqlException ex) { MostrarError(ex); }
            catch (InvalidOperationException ex) { MessageBox.Show(ex.Message); }
        }

        // Se limpian los campos y se restablecen los botones.
        private void LimpiarCampos()
        {
            idUsuario = 0;
            txtNombre.Clear();
            txtUsuario.Clear();
            txtContrasena.Clear();
            cmbRol.Enabled = true;
            cmbRol.SelectedIndex = -1;
            chkActivo.Enabled = true;
            chkActivo.Checked = true;
            dgvUsuarios.ClearSelection();
            btnGuardar.Enabled = true;
            btnEditar.Enabled = false;
            btnDesactivar.Enabled = false;
        }

        // Se pasan los datos de los campos al objeto.
        private Usuario LeerFormulario()
        {
            Usuario u = new Usuario();
            u.IdUsuario = idUsuario;
            u.NombreCompleto = txtNombre.Text.Trim();
            u.NombreUsuario = txtUsuario.Text.Trim();
            u.Contrasena = txtContrasena.Text;
            u.Rol = cmbRol.SelectedItem.ToString();
            u.Activo = chkActivo.Checked;
            return u;
        }

        // Se validan los campos antes de guardar.
        private bool ValidarCampos()
        {
            if (txtNombre.Text.Trim() == "" || txtUsuario.Text.Trim() == "" || cmbRol.SelectedIndex < 0)
            {
                MessageBox.Show("Complete nombre, usuario y rol.");
                return false;
            }
            if (idUsuario == 0 && string.IsNullOrWhiteSpace(txtContrasena.Text))
            {
                MessageBox.Show("Escriba una contraseña para la cuenta nueva.");
                txtContrasena.Focus();
                return false;
            }
            if (txtContrasena.Text != "" && string.IsNullOrWhiteSpace(txtContrasena.Text))
            {
                MessageBox.Show("La contraseña no puede contener solo espacios.");
                return false;
            }
            if (txtNombre.Text.Trim().Length > 100 || txtUsuario.Text.Trim().Length > 50)
            {
                MessageBox.Show("El nombre admite 100 caracteres y el usuario 50.");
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
                if (usuarioBD.Insertar(LeerFormulario()))
                {
                    MessageBox.Show("Usuario guardado.");
                    CargarUsuarios();
                }
            }
            catch (SqlException ex) { MostrarError(ex); }
            catch (InvalidOperationException ex) { MessageBox.Show(ex.Message); }
        }

        // Se carga el registro seleccionado para editarlo.
        private void dgvUsuarios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // Se ignora el clic en el encabezado de la tabla.
            DataRowView fila = (DataRowView)dgvUsuarios.Rows[e.RowIndex].DataBoundItem;
            idUsuario = Convert.ToInt32(fila["IdUsuario"]); // Se guarda el ID de la fila seleccionada.
            txtNombre.Text = fila["NombreCompleto"].ToString();
            txtUsuario.Text = fila["NombreUsuario"].ToString();
            txtContrasena.Clear();
            cmbRol.SelectedItem = fila["Rol"].ToString();
            chkActivo.Checked = Convert.ToBoolean(fila["Activo"]);
            bool esMiCuenta = idUsuario == Sesion.IdUsuarioActual;
            cmbRol.Enabled = !esMiCuenta;
            chkActivo.Enabled = !esMiCuenta;
            btnGuardar.Enabled = false;
            btnEditar.Enabled = true;
            btnDesactivar.Enabled = !esMiCuenta && chkActivo.Checked;
        }

        // Se guardan los cambios del registro seleccionado.
        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (idUsuario == 0 || !ValidarCampos()) return;
            try
            {
                if (usuarioBD.Actualizar(LeerFormulario()))
                {
                    MessageBox.Show("Usuario actualizado.");
                    CargarUsuarios();
                }
                else { MessageBox.Show("El usuario ya no existe."); CargarUsuarios(); }
            }
            catch (SqlException ex) { MostrarError(ex); }
            catch (InvalidOperationException ex) { MessageBox.Show(ex.Message); }
        }

        // Se pide confirmación antes de desactivar.
        private void btnDesactivar_Click(object sender, EventArgs e)
        {
            if (idUsuario == 0) return;
            if (MessageBox.Show("¿Desactivar el usuario seleccionado?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                if (usuarioBD.Desactivar(idUsuario)) MessageBox.Show("Usuario desactivado.");
                else MessageBox.Show("El usuario ya estaba inactivo o ya no existe.");
                CargarUsuarios();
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

        // Se muestra el mensaje del error de la base de datos.
        private void MostrarError(SqlException ex)
        {
            if (ex.Number == 2601 || ex.Number == 2627)
                MessageBox.Show("Ese nombre de usuario ya está registrado.");
            else if (ex.Number == 547)
                MessageBox.Show("Los datos no cumplen las reglas de usuarios. Revise el rol y los campos.");
            else MessageBox.Show("No se pudo completar la operación. Revise la conexión a la base de datos.");
        }
    }
}
