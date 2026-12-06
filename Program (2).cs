using System;
using System.Windows.Forms;
using RefugiodelLector.Forms;

namespace RefugiodelLector
{
    static class Program
    {
        [STAThread]
        // El programa empieza aquí y abre la pantalla de inicio de sesión.
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmLogin());
        }
    }
}
