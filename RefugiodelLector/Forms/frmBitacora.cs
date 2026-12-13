using System.Windows.Forms;
using System;
using System.Data;
using System.Threading.Tasks;

namespace RefugiodelLector.Forms
{
    public partial class frmBitacora : Form
    {
        private readonly BitacoraBD bitacoraBD = new BitacoraBD();
        private readonly UsuarioBD usuarioBD = new UsuarioBD();
        private bool ocupado;
        public frmBitacora()
        {
            InitializeComponent();
            Controls.Add(new Label { Text = "Últimos 500 registros que coinciden con los filtros", AutoSize = true, Location = new System.Drawing.Point(34, 228) });
        }
        private async void frmBitacora_Load(object sender, EventArgs e) { await Ejecutar(LimpiarFiltros); }

        private async Task Ejecutar(Func<Task> accion)
        {
            if (ocupado || IsDisposed) return;
            ocupado = true; Enabled = false;
            try { await accion(); }
            catch (Exception ex) { if (!IsDisposed) MessageBox.Show(ex.Message); }
            finally { ocupado = false; if (!IsDisposed) Enabled = true; }
        }
        private async Task LimpiarFiltros()
        {
            DataTable usuarios = await usuarioBD.Listar();
            var filtros = await bitacoraBD.ListarFiltros();
            DataTable entradas = await bitacoraBD.ListarApi();
            if (IsDisposed) return;
            DataRow todos = usuarios.NewRow(); todos["IdUsuario"] = 0; todos["NombreUsuario"] = "Todos"; usuarios.Rows.InsertAt(todos, 0);
            DataRow sinSesion = usuarios.NewRow(); sinSesion["IdUsuario"] = -1; sinSesion["NombreUsuario"] = "Sin sesión"; usuarios.Rows.InsertAt(sinSesion, 1);
            cmbUsuario.DisplayMember = "NombreUsuario"; cmbUsuario.ValueMember = "IdUsuario"; cmbUsuario.DataSource = usuarios; cmbUsuario.SelectedIndex = 0;
            cmbModulo.Items.Clear(); cmbModulo.Items.Add("Todos");
            foreach (var m in filtros.modulos) cmbModulo.Items.Add(m.modulo);
            cmbModulo.SelectedIndex = 0;
            cmbAccion.Items.Clear(); cmbAccion.Items.Add("Todos");
            foreach (var x in filtros.acciones) cmbAccion.Items.Add(x.accion);
            cmbAccion.SelectedIndex = 0;
            dtpDesde.Value = DateTime.Today; dtpHasta.Value = DateTime.Today; dtpDesde.Checked = false; dtpHasta.Checked = false;
            dgvBitacora.DataSource = entradas; dgvBitacora.ClearSelection();
        }
        private async Task CargarBitacora()
        {
            if (dtpDesde.Checked && dtpHasta.Checked && dtpDesde.Value.Date > dtpHasta.Value.Date)
            { MessageBox.Show("La fecha Desde no puede ser posterior a Hasta."); return; }
            DateTime? desde = dtpDesde.Checked ? (DateTime?)dtpDesde.Value.Date : null;
            DateTime? hasta = dtpHasta.Checked ? (DateTime?)dtpHasta.Value.Date : null;
            int usuario = cmbUsuario.SelectedValue == null ? 0 : Convert.ToInt32(cmbUsuario.SelectedValue);
            string modulo = cmbModulo.SelectedIndex <= 0 ? "" : cmbModulo.SelectedItem.ToString();
            string accion = cmbAccion.SelectedIndex <= 0 ? "" : cmbAccion.SelectedItem.ToString();
            DataTable entradas = await bitacoraBD.ListarApi(desde, hasta, usuario, modulo, accion);
            if (IsDisposed) return;
            dgvBitacora.DataSource = entradas; dgvBitacora.ClearSelection();
        }
        private async void btnFiltrar_Click(object sender, EventArgs e) { await Ejecutar(CargarBitacora); }
        private async void btnLimpiar_Click(object sender, EventArgs e) { await Ejecutar(LimpiarFiltros); }
    }
}
