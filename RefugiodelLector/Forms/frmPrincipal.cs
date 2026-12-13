using System;
using System.Windows.Forms;

namespace RefugiodelLector.Forms
{
    public partial class frmPrincipal : Form
    {
        public int IdUsuario { get; private set; }
        public bool CerroSesion { get; private set; }

        public frmPrincipal()
        {
            InitializeComponent();
        }

        // Se cierra la pantalla anterior y se abre el módulo seleccionado.
        private void AbrirEnPanel(Form formulario)
        {
            while (pnlContenido.Controls.Count > 0)
                pnlContenido.Controls[0].Dispose(); // Se libera la pantalla anterior antes de abrir la siguiente.
            formulario.TopLevel = false; // Permite colocar el formulario dentro del panel del menú.
            formulario.FormBorderStyle = FormBorderStyle.None;
            formulario.Dock = DockStyle.Fill; // El formulario ocupa todo el espacio del panel.
            this.pnlContenido.Controls.Add(formulario);
            formulario.Show();
        }

        public frmPrincipal(int idUsuario, string nombre, string rol) : this()
        {
            IdUsuario = idUsuario;
            lblUsuario.Text = "Usuario: " + nombre + " | Rol: " + rol;
            btnUsuarios.Visible = rol == "Administrador";
            btnBitacora.Visible = rol == "Administrador";
            btnUsuarios.Enabled = rol == "Administrador";
            btnBitacora.Enabled = rol == "Administrador";
        }

        // Se abre el módulo seleccionado.
        private void btnProductos_Click(object sender, EventArgs e) { AbrirEnPanel(new frmProductos()); }
        // Se abre el módulo seleccionado.
        private void btnCategorias_Click(object sender, EventArgs e) { AbrirEnPanel(new frmCategorias()); }
        // Se abre el módulo seleccionado.
        private void btnProveedores_Click(object sender, EventArgs e) { AbrirEnPanel(new frmProveedores()); }
        // Se abre el módulo seleccionado.
        private void btnClientes_Click(object sender, EventArgs e) { AbrirEnPanel(new frmClientes()); }
        // Se abre el módulo seleccionado.
        private void btnVentas_Click(object sender, EventArgs e) { AbrirEnPanel(new frmVentas()); }
        // Software IV - Persona 2: pantalla de reposición agrupada por proveedor.
        private void btnReposicion_Click(object sender, EventArgs e) { AbrirEnPanel(new frmReposicion()); }
        // Se abre el módulo seleccionado.
        private void btnUsuarios_Click(object sender, EventArgs e)
        {
            if (Sesion.RolActual == "Administrador") AbrirEnPanel(new frmUsuarios());
        }
        // Se abre el módulo seleccionado.
        private void btnBitacora_Click(object sender, EventArgs e)
        {
            if (Sesion.RolActual == "Administrador") AbrirEnPanel(new frmBitacora());
        }

        // El formulario de login confirma el cierre con POST /logout.
        private void frmPrincipal_FormClosed(object sender, FormClosedEventArgs e) { }

        // Se cierra la sesión y se vuelve al login.
        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            CerroSesion = true;
            this.Close();
        }
    }
}
