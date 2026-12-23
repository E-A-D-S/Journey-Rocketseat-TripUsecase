using System;
using System.Security.Cryptography;

namespace WebApi
{
    public class Key
    {
        /// <summary>
        /// Chave de assinatura dos tokens: vem da variável de ambiente Jwt__Key (32 caracteres ou mais).
        /// Sem a variável, uma chave aleatória é criada uma vez por execução.
        /// </summary>
        public static string Secret { get; } = Load();

        private static string Load()
        {
            var value = Environment.GetEnvironmentVariable("Jwt__Key");
            if (string.IsNullOrEmpty(value))
                return Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
            if (value.Length < 32)
                throw new InvalidOperationException("Jwt__Key precisa ter 32 caracteres ou mais.");
            return value;
        }
    }
}
