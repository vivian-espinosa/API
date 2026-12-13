using System.Windows.Forms;
using System;
using System.Data;
using System.Threading.Tasks;
using System.IO;
using System.Text;
using System.Linq;

namespace RefugiodelLector.Forms
{
    public partial class frmUsuarios : Form
    {
        private UsuarioBD usuarioBD = new UsuarioBD();
        private int idUsuario = 0;
        private bool ocupado;

        public frmUsuarios()
        {
            InitializeComponent();
            LimpiarCampos();
            btnReporte.Click += btnReporte_Click;
        }

        // Se cargan los datos al abrir la pantalla.
        private async void frmUsuarios_Load(object sender, EventArgs e)
        { await Ejecutar(CargarUsuarios); }

        private async Task CargarUsuarios()
        {
            DataTable tabla = await usuarioBD.Listar();
            if (IsDisposed) return;
            dgvUsuarios.DataSource = tabla;
            LimpiarCampos();
        }

        private async Task Ejecutar(Func<Task> accion)
        {
            if (ocupado || IsDisposed) return;
            ocupado = true; grpDatos.Enabled = false; dgvUsuarios.Enabled = false; btnReporte.Enabled = false;
            try { await accion(); }
            catch (Exception ex) { if (!IsDisposed) MessageBox.Show(ex.Message); }
            finally { ocupado = false; if (!IsDisposed) { grpDatos.Enabled = true; dgvUsuarios.Enabled = true; btnReporte.Enabled = true; } }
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
            if (txtContrasena.Text.Length > 0 && txtContrasena.Text.Length < 8)
            { MessageBox.Show("La contraseña debe tener al menos 8 caracteres."); return false; }
            return true;
        }

        // Se validan los datos y se llama al método para guardar.
        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;
            await Ejecutar(async () => { await usuarioBD.Insertar(LeerFormulario()); if (!IsDisposed) { MessageBox.Show("Usuario guardado."); await CargarUsuarios(); } });
        }

        // Se carga el registro seleccionado para editarlo.
        private void dgvUsuarios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (ocupado || e.RowIndex < 0 || dgvUsuarios.Rows[e.RowIndex].DataBoundItem == null) return; // Se ignora el clic en el encabezado de la tabla.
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
        private async void btnEditar_Click(object sender, EventArgs e)
        {
            if (idUsuario == 0 || !ValidarCampos()) return;
            await Ejecutar(async () => { await usuarioBD.Actualizar(LeerFormulario()); if (!IsDisposed) { MessageBox.Show("Usuario actualizado."); await CargarUsuarios(); } });
        }

        private async void btnDesactivar_Click(object sender, EventArgs e)
        {
            if (idUsuario == 0 || idUsuario == Sesion.IdUsuarioActual) return;
            if (MessageBox.Show("¿Desactivar el usuario seleccionado?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            await Ejecutar(async () => { await usuarioBD.Desactivar(idUsuario); if (!IsDisposed) { MessageBox.Show("Usuario desactivado."); await CargarUsuarios(); } });
        }

        // Se limpian los campos o filtros.
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            txtNombre.Focus();
        }

        // Reporte exportable por rol, con datos actuales de la API, sin contraseñas.
        private async void btnReporte_Click(object sender, EventArgs e)
        {
            await Ejecutar(async () =>
            {
                DataTable usuarios = await usuarioBD.Listar();
                if (IsDisposed) return;
                using (var dialogo = new SaveFileDialog { Filter = "CSV (*.csv)|*.csv", FileName = "Usuarios_por_rol.csv", DefaultExt = "csv" })
                {
                    if (dialogo.ShowDialog(this) != DialogResult.OK) return;
                    var csv = new StringBuilder("Rol;Activos;Inactivos;Total\r\n");
                    foreach (string rol in new[] { "Administrador", "Vendedor" })
                    {
                        var filas = usuarios.AsEnumerable().Where(f => f.Field<string>("Rol") == rol).ToList();
                        int activos = filas.Count(f => f.Field<bool>("Activo"));
                        csv.AppendLine(rol + ";" + activos + ";" + (filas.Count - activos) + ";" + filas.Count);
                    }
                    File.WriteAllText(dialogo.FileName, csv.ToString(), new UTF8Encoding(true));
                    MessageBox.Show("Reporte exportado correctamente.");
                }
            });
        }
    }
}
