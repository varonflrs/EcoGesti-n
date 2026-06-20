namespace EcologiaIntegral.Security
{
    public static class EncryptionService
    {
        /// <summary>
        /// Genera un hash seguro BCrypt a partir de una contraseña en texto plano.
        /// </summary>
        public static string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        /// <summary>
        /// Verifica si una contraseña coincide con su hash almacenado.
        /// </summary>
        public static bool VerifyPassword(string password, string hashedPassword)
        {
            try
            {
                if (string.IsNullOrEmpty(hashedPassword) || hashedPassword == "S/P")
                {
                    return false;
                }
                return BCrypt.Net.BCrypt.Verify(password, hashedPassword);
            }
            catch
            {
                // En caso de que el hash sea inválido u ocurra un error
                return false;
            }
        }
    }
}
