using System.Security.Cryptography;

namespace ApiBee.Clases
{
    /// <summary>
    /// Manejo seguro de contrasenas: hash con sal (PBKDF2-SHA256).
    /// Formato guardado: PBKDF2-SHA256$iteraciones$salBase64$hashBase64
    /// </summary>
    internal static class clSeguridad
    {
        private const string Prefijo = "PBKDF2-SHA256";
        private const int Iteraciones = 100000;
        private const int TamanoSal = 16;
        private const int TamanoHash = 32;

        public static string CrearHash(string contrasena)
        {
            byte[] sal = RandomNumberGenerator.GetBytes(TamanoSal);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(contrasena, sal, Iteraciones, HashAlgorithmName.SHA256, TamanoHash);
            return $"{Prefijo}${Iteraciones}${Convert.ToBase64String(sal)}${Convert.ToBase64String(hash)}";
        }

        /// <summary>True si el valor guardado ya es un hash (y no una contrasena en texto plano).</summary>
        public static bool EsHash(string guardado)
        {
            return guardado.StartsWith(Prefijo + "$", StringComparison.Ordinal);
        }

        public static bool Verificar(string contrasena, string guardado)
        {
            if (!EsHash(guardado))
            {
                // Compatibilidad con bases antiguas que guardaban la contrasena en texto plano.
                return CryptographicOperations.FixedTimeEquals(
                    System.Text.Encoding.UTF8.GetBytes(contrasena),
                    System.Text.Encoding.UTF8.GetBytes(guardado));
            }

            string[] partes = guardado.Split('$');
            if (partes.Length != 4 || !int.TryParse(partes[1], out int iteraciones)) return false;

            try
            {
                byte[] sal = Convert.FromBase64String(partes[2]);
                byte[] esperado = Convert.FromBase64String(partes[3]);
                byte[] calculado = Rfc2898DeriveBytes.Pbkdf2(contrasena, sal, iteraciones, HashAlgorithmName.SHA256, esperado.Length);
                return CryptographicOperations.FixedTimeEquals(calculado, esperado);
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}
