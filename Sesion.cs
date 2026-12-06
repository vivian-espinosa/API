using System;

namespace RefugiodelLector
{
    internal static class Sesion
    {
        
        public static int? IdUsuarioActual { get; set; } // Se guarda el ID del usuario conectado. null indica que no hay sesión.
        public static string RolActual { get; set; } // Se guarda el rol del usuario conectado.

        // Se comprueba que el usuario sea administrador.
        public static void VerificarAdministrador()
        {
            UsuarioBD usuarioBD = new UsuarioBD();
            if (!usuarioBD.EsAdministrador(IdUsuarioActual))
                throw new InvalidOperationException("Esta opción requiere un administrador activo.");
        }
    }
}
