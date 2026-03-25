using System;
using System.Text;

namespace PlayfairCipherApp
{
    public class PlayfairCipher
    {
        private readonly char[,] _matrix = new char[5, 5];

        public PlayfairCipher(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
                throw new ArgumentException("Ключ не может быть пустым.", nameof(key));

            BuildMatrix(key);
        }


        private void BuildMatrix(string key)
        {
            bool[] used = new bool[26];
            used['J' - 'A'] = true; 

            var order = new System.Collections.Generic.List<char>();

            foreach (char c in key.ToUpper())
            {
                if (!char.IsLetter(c)) continue;
                char ch = c == 'J' ? 'I' : c;
                int idx = ch - 'A';
                if (!used[idx])
                {
                    used[idx] = true;
                    order.Add(ch);
                }
            }

            for (char c = 'A'; c <= 'Z'; c++)
            {
                if (!used[c - 'A'])
                    order.Add(c);
            }

            for (int i = 0; i < 25; i++)
                _matrix[i / 5, i % 5] = order[i];
        }

        public char[,] GetMatrix() => (char[,])_matrix.Clone();


        public string PrepareText(string text)
        {
            if (string.IsNullOrEmpty(text))
                return string.Empty;

            var sb = new StringBuilder();
            foreach (char c in text.ToUpper())
            {
                if (!char.IsLetter(c)) continue;
                sb.Append(c == 'J' ? 'I' : c);
            }

            var result = new StringBuilder();
            int pos = 0;
            string clean = sb.ToString();

            while (pos < clean.Length)
            {
                char first = clean[pos];
                result.Append(first);
                pos++;

                if (pos >= clean.Length)
                {
                    result.Append('X'); 
                    break;
                }

                char second = clean[pos];
                if (first == second)
                {
                    result.Append('X'); 
                }
                else
                {
                    result.Append(second);
                    pos++;
                }
            }

            return result.ToString();
        }

        private (int row, int col) FindPosition(char c)
        {
            for (int r = 0; r < 5; r++)
                for (int col = 0; col < 5; col++)
                    if (_matrix[r, col] == c)
                        return (r, col);
            throw new InvalidOperationException($"Символ '{c}' не найден в матрице.");
        }

        public string Encrypt(string plainText)
        {
            if (string.IsNullOrEmpty(plainText))
                throw new ArgumentException("Текст для шифрования не может быть пустым.", nameof(plainText));

            string prepared = PrepareText(plainText);
            return ProcessBigrams(prepared, encrypt: true);
        }

        public string Decrypt(string cipherText)
        {
            if (string.IsNullOrEmpty(cipherText))
                throw new ArgumentException("Зашифрованный текст не может быть пустым.", nameof(cipherText));

            string clean = CleanText(cipherText);
            if (clean.Length % 2 != 0)
                throw new ArgumentException("Зашифрованный текст должен иметь чётное количество символов.");

            return ProcessBigrams(clean, encrypt: false);
        }

        private string CleanText(string text)
        {
            var sb = new StringBuilder();
            foreach (char c in text.ToUpper())
            {
                if (!char.IsLetter(c)) continue;
                sb.Append(c == 'J' ? 'I' : c);
            }
            return sb.ToString();
        }


        private string ProcessBigrams(string text, bool encrypt)
        {
            int shift = encrypt ? 1 : -1;
            var result = new StringBuilder();

            for (int i = 0; i < text.Length; i += 2)
            {
                char a = text[i];
                char b = text[i + 1];

                var (r1, c1) = FindPosition(a);
                var (r2, c2) = FindPosition(b);

                if (r1 == r2)
                {
                    result.Append(_matrix[r1, (c1 + shift + 5) % 5]);
                    result.Append(_matrix[r2, (c2 + shift + 5) % 5]);
                }
                else if (c1 == c2)
                {
                    result.Append(_matrix[(r1 + shift + 5) % 5, c1]);
                    result.Append(_matrix[(r2 + shift + 5) % 5, c2]);
                }
                else
                {
                    result.Append(_matrix[r1, c2]);
                    result.Append(_matrix[r2, c1]);
                }
            }

            return result.ToString();
        }
    }
}
