namespace RefugiodelLector
{
    // Aquí van los datos de la cuenta; UsuarioBD protege la clave con Seguridad.
    public class Usuario
    {
        public int IdUsuario { get; set; }
        public string NombreCompleto { get; set; }
        public string NombreUsuario { get; set; }
        public string Contrasena { get; set; }
        public string Rol { get; set; }
        public bool Activo { get; set; }
    }
}
