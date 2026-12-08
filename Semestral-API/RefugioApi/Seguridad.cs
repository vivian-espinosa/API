using System.Security.Cryptography;

namespace RefugioApi;
internal static class Seguridad
{
    // Se conserva el algoritmo y las iteraciones de la base de datos original.
    public static bool ComprobarContrasena(string contrasena, byte[] sal, int iteraciones, byte[] hashGuardado)
    {
        if (sal.Length != 16 || hashGuardado.Length != 32 || iteraciones < 1 || iteraciones > 1000000) return false;
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(contrasena, sal, iteraciones, HashAlgorithmName.SHA256, 32);
        try { return CryptographicOperations.FixedTimeEquals(hash, hashGuardado); }
        finally { CryptographicOperations.ZeroMemory(hash); }
    }
}
