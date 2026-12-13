using System;
using System.Data;
using System.Net.Http;
using System.Threading.Tasks;

namespace RefugiodelLector
{
    // Se conservan las tablas de WinForms, pero los datos ahora vienen por HTTP/JSON.
    public class UsuarioBD
    {
        public async Task<Usuario> ValidarUsuario(string usuario, string contrasena)
        {
            var resultado = await ClienteApi.Peticion<LoginApi>(HttpMethod.Post, "login", new { nombreUsuario = usuario, contrasena = contrasena });
            if (resultado == null || resultado.usuario == null || string.IsNullOrEmpty(resultado.token))
                throw new InvalidOperationException("Respuesta de inicio de sesión inválida.");
            Sesion.Token = resultado.token;
            return new Usuario { IdUsuario = resultado.usuario.idUsuario, NombreCompleto = resultado.usuario.nombreCompleto, Rol = resultado.usuario.rol, Activo = true };
        }
        public async Task<DataTable> Listar()
        {
            Sesion.VerificarAdministrador();
            var lista = await ClienteApi.Peticion<UsuarioApi[]>(HttpMethod.Get, "usuarios");
            DataTable tabla = new DataTable();
            tabla.Columns.Add("IdUsuario", typeof(int)); tabla.Columns.Add("NombreCompleto"); tabla.Columns.Add("NombreUsuario"); tabla.Columns.Add("Rol"); tabla.Columns.Add("Activo", typeof(bool)); tabla.Columns.Add("Estado");
            foreach (var u in lista) tabla.Rows.Add(u.idUsuario, u.nombreCompleto, u.nombreUsuario, u.rol, u.activo, u.activo ? "Activo" : "Inactivo");
            return tabla;
        }
        public async Task<bool> Insertar(Usuario u)
        {
            Sesion.VerificarAdministrador();
            await ClienteApi.Peticion<object>(HttpMethod.Post, "usuarios", u); return true;
        }
        public async Task<bool> Actualizar(Usuario u)
        {
            Sesion.VerificarAdministrador();
            await ClienteApi.Peticion<object>(HttpMethod.Put, "usuarios/" + u.IdUsuario, u); return true;
        }
        public async Task<bool> Desactivar(int id)
        {
            Sesion.VerificarAdministrador();
            await ClienteApi.Peticion<object>(HttpMethod.Delete, "usuarios/" + id); return true;
        }
        public class UsuarioApi
        {
            public int idUsuario { get; set; }
            public string nombreCompleto { get; set; }
            public string nombreUsuario { get; set; }
            public string rol { get; set; }
            public bool activo { get; set; }
        }
        public class LoginApi { public string token { get; set; } public UsuarioApi usuario { get; set; } }
    }
}
