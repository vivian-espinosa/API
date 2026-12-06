using System.Security.Cryptography;

namespace RefugiodelLector
{
    internal static class Seguridad
    {
        // Se genera la sal y el hash de la contraseña.
        // out permite devolver la sal además del hash que retorna el método.
        public static byte[] CrearHash(string contrasena, out byte[] sal)
        {
            sal = new byte[16]; // La sal es un dato aleatorio para que cuentas con la misma clave tengan hashes distintos.
            using (RandomNumberGenerator generador = RandomNumberGenerator.Create())
                generador.GetBytes(sal); // Se llena la sal con valores aleatorios.
            using (Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(
                contrasena, sal, 100000, HashAlgorithmName.SHA256)) // Se usa PBKDF2 con SHA256 y 100 000 repeticiones para calcular el hash.
                return pbkdf2.GetBytes(32); // Se devuelve un hash de 32 bytes.
        }

        // Se calcula el hash de la clave escrita para comprobarla.
        public static bool ComprobarContrasena(string contrasena, byte[] sal, int iteraciones, byte[] hashGuardado)
        {
            using (Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(
                contrasena, sal, iteraciones, HashAlgorithmName.SHA256))
            {
                byte[] hashCalculado = pbkdf2.GetBytes(hashGuardado.Length);
                // Se comparan los hashes. Si diferencias queda en 0, coinciden.
                int diferencias = 0;
                for (int i = 0; i < hashGuardado.Length; i++)
                    diferencias |= hashCalculado[i] ^ hashGuardado[i]; // ^ detecta diferencias entre los bytes y |= las acumula sin salir antes del ciclo.
                return diferencias == 0;
            }
        }
    }
}

