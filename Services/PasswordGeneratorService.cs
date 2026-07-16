using System;
using System.Security.Cryptography;
using System.Text;

namespace CongratulationsApp.Services
{
    // Интерфейс для внедрения зависимостей (DI)
    public interface IPasswordGenerator
    {
        string Generate(int length = 16, bool includeSpecialChars = true);
    }

    // Реализация генератора
    public class SecurePasswordGenerator : IPasswordGenerator
    {
        private const string LowerCase = "abcdefghijklmnopqrstuvwxyz";
        private const string UpperCase = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        private const string Digits = "0123456789";
        private const string SpecialChars = "!@#$%^&*()_-+=[]{}|;:,.<>?";

        public string Generate(int length = 16, bool includeSpecialChars = true)
        {
            if (length < 8) 
                length = 8; // Минимальная длина для безопасности

            // Формируем алфавит
            var alphabet = LowerCase + UpperCase + Digits;
            if (includeSpecialChars)
            {
                alphabet += SpecialChars;
            }

            var result = new StringBuilder(length);
            byte[] randomBytes = new byte[length];

            // Генерируем криптографически случайные байты
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomBytes);
            }

            // Собираем пароль
            for (int i = 0; i < length; i++)
            {
                // Использование остатка от деления для выбора символа
                int charIndex = randomBytes[i] % alphabet.Length;
                result.Append(alphabet[charIndex]);
            }

            return result.ToString();
        }
    }
}
