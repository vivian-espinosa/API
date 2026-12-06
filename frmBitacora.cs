using System.Windows.Forms;
using System;
using System.Data;
using System.Data.SqlClient;

namespace RefugiodelLector.Forms
{
    public partial class frmBitacora : Form
    {
        private BitacoraBD bitacoraBD = new BitacoraBD();
        private UsuarioBD usuarioBD = new UsuarioBD();

        public frmBitacora()
        {
            InitializeComponent();
        }

        // Se cargan los datos al abrir la pantalla.
        private void frmBitacora_Load(object sender, EventArgs e)
        {
            LimpiarFiltros();
        }

        // Se restablecen los filtros de la bitácora.
        private void LimpiarFiltros()
        {
            try
            {
                DataTable usuarios = usuarioBD.Listar();
                DataRow todos = usuarios.NewRow();
                todos["IdUsuario"] = 0;
                todos["NombreUsuario"] = "Todos";
                usuarios.Rows.InsertAt(todos, 0);
                DataRow sinSesion = usuarios.NewRow();
                sinSesion["IdUsuario"] = -1;
                sinSesion["NombreUsuario"] = "Sin sesión";
                usuarios.Rows.InsertAt(sinSesion, 1);
                cmbUsuario.DisplayMember = "NombreUsuario"; // Indica el campo que se muestra como texto en la lista.
                cmbUsuario.ValueMember = "IdUsuario"; // Indica el campo que se usa como valor, normalmente el ID.
                cmbUsuario.DataSource = usuarios;
                cmbUsuario.SelectedIndex = 0;

                cmbModulo.Items.Clear();
                cmbModulo.Items.Add("Todos");
                foreach (DataRow fila in bitacoraBD.ListarModulos().Rows)
                    cmbModulo.Items.Add(fila["Modulo"].ToString());
                cmbModulo.SelectedIndex = 0;
                cmbAccion.Items.Clear();
                cmbAccion.Items.Add("Todos");
                foreach (DataRow fila in bitacoraBD.ListarAcciones().Rows)
                    cmbAccion.Items.Add(fila["Accion"].ToString());
                cmbAccion.SelectedIndex = 0;
                dtpDesde.Value = DateTime.Today;
                dtpHasta.Value = DateTime.Today;
                dtpDesde.Checked = false;
                dtpHasta.Checked = false;
                CargarBitacora();
            }
            catch (SqlException) { MessageBox.Show("No se pudieron cargar los filtros. Revise la conexión."); }
            catch (InvalidOperationException ex) { MessageBox.Show(ex.Message); }
        }

        // Se cargan los datos en la pantalla.
        private void CargarBitacora()
        {
            if (dtpDesde.Checked && dtpHasta.Checked && dtpDesde.Value.Date > dtpHasta.Value.Date)
            {
                MessageBox.Show("La fecha Desde no puede ser posterior a Hasta.");
                return;
            }
            try
            {
                DateTime? desde = dtpDesde.Checked ? (DateTime?)dtpDesde.Value.Date : null;
                DateTime? hasta = dtpHasta.Checked ? (DateTime?)dtpHasta.Value.Date : null;
                int usuario = cmbUsuario.SelectedValue == null ? 0 : Convert.ToInt32(cmbUsuario.SelectedValue);
                string modulo = cmbModulo.SelectedIndex <= 0 ? "" : cmbModulo.SelectedItem.ToString();
                string accion = cmbAccion.SelectedIndex <= 0 ? "" : cmbAccion.SelectedItem.ToString();
                dgvBitacora.DataSource = bitacoraBD.Listar(desde, hasta, usuario, modulo, accion);
                dgvBitacora.ClearSelection();
            }
            catch (SqlException) { MessageBox.Show("No se pudo consultar la bitácora. Revise la conexión."); }
            catch (InvalidOperationException ex) { MessageBox.Show(ex.Message); }
        }

        // Se consulta la bitácora con los filtros seleccionados.
        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            CargarBitacora();
        }

        // Se limpian los campos o filtros.
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarFiltros();
        }
    }
}
