using System;
using System.Linq;
using System.Text;

namespace ColumnarTranspositionCipher
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите текст для шифрования: ");
            string inputText = Console.ReadLine();

            Console.Write("Введите ключ: ");
            string key = Console.ReadLine();

            char pad = 'Х';

            try
            {
                string normalizedText = RemoveSpacesAndToUpper(inputText);
                if (normalizedText == null)
                {
                    Console.WriteLine("Ошибка: введён пустой текст.");
                    return;
                }

                Console.WriteLine($"Исходный нормализованный текст: {normalizedText}");

                string encrypted = EncryptColumn(normalizedText, key, pad);
                Console.WriteLine($"Зашифровано: {encrypted}");

                string decrypted = DecryptColumn(encrypted, key, pad);
                Console.WriteLine($"Расшифровано: {decrypted}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }

        static string RemoveSpacesAndToUpper(string s)
        {
            if (string.IsNullOrEmpty(s))
                return null;

            StringBuilder sb = new StringBuilder();
            foreach (char c in s)
            {
                if (!char.IsWhiteSpace(c))
                    sb.Append(char.ToUpperInvariant(c));
            }
            return sb.ToString();
        }

        static int[] GetColumnOrder(string key)
        {
            return key.ToUpperInvariant()
                      .Select((ch, i) => new { Ch = ch, Index = i })
                      .OrderBy(x => x.Ch)
                      .ThenBy(x => x.Index)
                      .Select(x => x.Index)
                      .ToArray();
        }

        static string EncryptColumn(string text, string key, char pad = 'Х')
        {
            int cols = key.Length;
            int rows = (text.Length + cols - 1) / cols;
            char[,] grid = new char[rows, cols];
            int p = 0;

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if (p < text.Length)
                        grid[i, j] = text[p++];
                    else
                        grid[i, j] = pad;
                }
            }

            int[] order = GetColumnOrder(key);
            StringBuilder result = new StringBuilder(rows * cols);

            foreach (int colIndex in order)
            {
                for (int i = 0; i < rows; i++)
                {
                    result.Append(grid[i, colIndex]);
                }
            }

            return result.ToString();
        }

        static string DecryptColumn(string cipher, string key, char pad = 'Х')
        {
            int cols = key.Length;
            int rows = cipher.Length / cols;

            if (cipher.Length != rows * cols)
                throw new ArgumentException("Длина шифртекста некратна длине ключа.");

            char[,] grid = new char[rows, cols];
            int[] order = GetColumnOrder(key);
            int p = 0;

            foreach (int colIndex in order)
            {
                for (int i = 0; i < rows; i++)
                {
                    grid[i, colIndex] = cipher[p++];
                }
            }

            StringBuilder result = new StringBuilder(rows * cols);
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    result.Append(grid[i, j]);
                }
            }

            return result.ToString().TrimEnd(pad);
        }
    }
}