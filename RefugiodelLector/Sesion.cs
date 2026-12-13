using System;

namespace RefugiodelLector
{
    internal static class Sesion
    {
        public static int? IdUsuarioActual { get; set; }
        public static string RolActual { get; set; }
        public static string Token { get; set; }
        public static void Limpiar() { IdUsuarioActual = null; RolActual = null; Token = null; }
        // Esta comprobación es de interfaz; la API valida el rol y la cuenta en cada petición.
        public static void VerificarAdministrador()
        {
            if (string.IsNullOrEmpty(Token) || RolActual != "Administrador")
                throw new InvalidOperationException("Esta opción requiere un administrador activo.");
        }
    }
}
