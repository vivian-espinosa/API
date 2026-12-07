namespace RefugiodelLector
{
    // Aquí van los datos del cliente y su estado activo o inactivo.
    public class Cliente
    {
        public int IdCliente { get; set; }
        public string Nombre { get; set; }
        public string Cedula { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; }
        public bool Activo { get; set; }
    }
}
