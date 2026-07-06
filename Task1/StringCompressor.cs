using System.Text;

namespace Task1
{
    public class StringCompressor
    {
        public string Compress(string? input)
        {
            string checkedInput = ValidateInput(input, true);

            char currentChar = checkedInput[0];
            int currentCount = 1;
            StringBuilder sb = new();

            for (int i = 1; i < checkedInput.Length; i++)
            {
                if (currentChar == checkedInput[i])
                {
                    currentCount++;
                    continue;
                }

                AppendCompressedSymbols(sb, currentChar, currentCount);
                currentChar = checkedInput[i];
                currentCount = 1;
            }

            AppendCompressedSymbols(sb, currentChar, currentCount);

            return sb.ToString();
        }

        public string Decompress(string? input)
        {
            string checkedInput = ValidateInput(input, false);

            char currentChar = checkedInput[0];
            StringBuilder numberOfSymbols = new();
            StringBuilder sb = new();

            for (int i = 1; i < checkedInput.Length; i++)
            {
                if (char.IsDigit(checkedInput[i]))
                {
                    if (checkedInput[i] == '0' && numberOfSymbols.Length == 0)
                    {
                        throw new ArgumentException(
                            "Количество не должно быть равным 0 или начинаться с 0", 
                            nameof(input));
                    }

                    numberOfSymbols.Append(checkedInput[i]);
                    continue;
                }

                AppendDecompressedSymbols(sb, currentChar, numberOfSymbols);

                currentChar = checkedInput[i];
            }

            AppendDecompressedSymbols(sb, currentChar, numberOfSymbols);

            return sb.ToString();
        }

        private static string ValidateInput(string? input, bool isCompression)
        {
            if (input == null)
            {
                throw new ArgumentNullException(nameof(input), "Строка не объявлена");
            }

            if (input == "")
            {
                throw new ArgumentException("Строка не должна быть пустой", nameof(input));
            }

            if (isCompression)
            {
                foreach (char c in input)
                {
                    if (c < 'a' || c > 'z')
                    {
                        throw new ArgumentException("Строка должна состоять из строчных букв латиницы", nameof(input));
                    }
                }
            }
            else
            {
                if (char.IsDigit(input[0]))
                {
                    throw new ArgumentException("Строка не должна начинаться с цифры", nameof(input));
                }

                foreach (char c in input)
                {
                    if (!char.IsDigit(c) && (c < 'a' || c > 'z'))
                    {
                        throw new ArgumentException("Строка должна состоять из строчных букв латиницы или цифр", nameof(input));
                    }
                }
            }

            return input;
        }

        private static void AppendDecompressedSymbols(
            StringBuilder result,
            char symbol,
            StringBuilder numberOfSymbols)
        {
            if (numberOfSymbols.Length == 0)
            {
                result.Append(symbol);
                return;
            }

            if (!int.TryParse(numberOfSymbols.ToString(), out int count))
            {
                throw new ArgumentException(
                    "Количество повторений задано некорректно");
            }

            if (count < 2)
            {
                throw new ArgumentException(
                    "Количество повторений не должно быть равным 1");
            }

            result.Append(symbol, count);
            numberOfSymbols.Clear();
        }

        private static void AppendCompressedSymbols(
            StringBuilder result,
            char symbol,
            int count)
        {
            result.Append(symbol);

            if (count > 1) { result.Append(count); }
        }
    }
}
