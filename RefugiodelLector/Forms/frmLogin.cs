using System;
using System.Net.Http;
using System.Windows.Forms;

namespace RefugiodelLector.Forms
{
    public partial class frmLogin : Form
    {
        private bool ocupado;
        public frmLogin()
        {
            InitializeComponent();
            FormClosing += (sender, e) => { if (ocupado) e.Cancel = true; };
        }
        private void chkMostrarContrasena_CheckedChanged(object sender, EventArgs e)
        { txtContrasena.UseSystemPasswordChar = !chkMostrarContrasena.Checked; }

        private async void btnIniciarSesion_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim(), contrasena = txtContrasena.Text;
            if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(contrasena))
            { MessageBox.Show("Escriba su usuario y contraseña."); return; }
            if (ocupado) return;
            ocupado = true;
            btnIniciarSesion.Enabled = false; txtUsuario.Enabled = false; txtContrasena.Enabled = false;
            bool salir = false;
            try
            {
                Sesion.Limpiar();
                Usuario cuenta = await new UsuarioBD().ValidarUsuario(usuario, contrasena);
                Sesion.IdUsuarioActual = cuenta.IdUsuario;
                Sesion.RolActual = cuenta.Rol;
                txtContrasena.Clear();
                Hide();
                using (frmPrincipal principal = new frmPrincipal(cuenta.IdUsuario, cuenta.NombreCompleto, cuenta.Rol))
                { principal.ShowDialog(); salir = !principal.CerroSesion; }
            }
            catch (Exception ex) { if (!IsDisposed) MessageBox.Show(ex.Message); }
            finally
            {
                if (!string.IsNullOrEmpty(Sesion.Token))
                {
                    try { await ClienteApi.Peticion<object>(HttpMethod.Post, "logout"); }
                    catch (Exception) { if (!IsDisposed && !salir) MessageBox.Show("Sesión local cerrada. No se pudo confirmar la salida en la API."); }
                }
                Sesion.Limpiar();
                ocupado = false;
                if (!IsDisposed)
                {
                    if (salir) Close();
                    else { Show(); btnIniciarSesion.Enabled = true; txtUsuario.Enabled = true; txtContrasena.Enabled = true; txtContrasena.Clear(); txtContrasena.Focus(); }
                }
            }
        }
    }
}
