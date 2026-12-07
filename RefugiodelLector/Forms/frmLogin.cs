using System;
using System.Windows.Forms;

namespace RefugiodelLector.Forms
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void chkMostrarContrasena_CheckedChanged(object sender, EventArgs e)
        {
            txtContrasena.UseSystemPasswordChar = !chkMostrarContrasena.Checked;
        }

        // Se comprueban las credenciales antes de abrir el menú.
        private void btnIniciarSesion_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string contrasena = txtContrasena.Text;
            if (usuario == "" || contrasena == "")
            {
                MessageBox.Show("Escriba su usuario y contraseña.");
                return;
            }
            try
            {
                UsuarioBD usuarioBD = new UsuarioBD();
                BitacoraBD bitacoraBD = new BitacoraBD();
                Usuario cuenta = usuarioBD.ValidarUsuario(usuario, contrasena);
                if (cuenta == null)
                {
                    Bitacora entrada = new Bitacora();
                    entrada.IdUsuario = null;
                    entrada.Modulo = "Login";
                    entrada.Accion = "Login fallido";
                    entrada.Descripcion = "Credenciales incorrectas o cuenta inactiva.";
                    bitacoraBD.Registrar(entrada);
                    MessageBox.Show("Usuario o contraseña incorrectos, o usuario inactivo.");
                    txtContrasena.Clear();
                    txtContrasena.Focus();
                    return;
                }
                Bitacora acceso = new Bitacora();
                acceso.IdUsuario = cuenta.IdUsuario;
                acceso.Modulo = "Login";
                acceso.Accion = "Iniciar sesión";
                acceso.Descripcion = "Inicio de sesión correcto.";
                bitacoraBD.Registrar(acceso);
                Sesion.IdUsuarioActual = cuenta.IdUsuario;
                Sesion.RolActual = cuenta.Rol;
                this.Hide();
                using (frmPrincipal principal = new frmPrincipal(cuenta.IdUsuario, cuenta.NombreCompleto, cuenta.Rol))
                {
                    principal.ShowDialog();
                    if (!principal.CerroSesion)
                    {
                        this.Close();
                        return;
                    }
                }
                txtContrasena.Clear();
                this.Show();
                txtContrasena.Focus();
            }
            catch (Exception)
            {
                Sesion.IdUsuarioActual = null;
                Sesion.RolActual = null;
                this.Show();
                MessageBox.Show("No se pudo iniciar sesión. Revise el servidor y la base " +
                    "RefugioDelLector configurados en App.config.");
            }
        }
    }
}
