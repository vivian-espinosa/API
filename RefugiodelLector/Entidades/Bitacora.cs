using System;

namespace RefugiodelLector
{
    // Estos son los datos de una operación; BitacoraBD se encarga de guardarlos.
    public class Bitacora
    {
        public int IdBitacora { get; set; }
        public DateTime Fecha { get; set; }
        public int? IdUsuario { get; set; }
        public string Modulo { get; set; }
        public string Accion { get; set; }
        public string Descripcion { get; set; }
    }
}
