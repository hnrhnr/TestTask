using System.Text;
using Task3.Formatters;
using Task3.LogParsers;
using Task3.Objects;

namespace Task3.Processors
{
    public class LogProcessor
    {
        private readonly ComplexLogParser _parser;
        private readonly LogFormatter _formatter;

        public LogProcessor(
            ComplexLogParser parser,
            LogFormatter formatter)
        {
            _parser = parser;
            _formatter = formatter;
        }

        public void Process(
            string inputFilePath,
            string outputFilePath)
        {
            if (string.IsNullOrWhiteSpace(inputFilePath))
            {
                throw new ArgumentException(
                    "Путь к файлу с исходными логами не должен быть пустым",
                    nameof(inputFilePath));
            }

            if (string.IsNullOrWhiteSpace(outputFilePath))
            {
                throw new ArgumentException(
                    "Путь к файлу с обработанными логами не должен быть пустым",
                    nameof(outputFilePath));
            }

            if (!File.Exists(inputFilePath))
            {
                throw new FileNotFoundException(
                    "Входной файл не найден.",
                    inputFilePath);
            }

            string? outputDirectory = Path.GetDirectoryName(outputFilePath);

            if (!string.IsNullOrWhiteSpace(outputDirectory))
            {
                Directory.CreateDirectory(outputDirectory);
            }

            string problemsFilePath = Path.Combine(
                outputDirectory ?? string.Empty,
                "problems.txt");

            using StreamReader reader = new(
                inputFilePath,
                Encoding.UTF8);

            using StreamWriter outputWriter = new(
                outputFilePath,
                append: true,
                Encoding.UTF8);

            using StreamWriter problemsWriter = new(
                problemsFilePath,
                append: true,
                Encoding.UTF8);

            string? line;

            while ((line = reader.ReadLine()) != null)
            {
                if (_parser.TryParse(line, out LogRecord? log) && log != null)
                {
                    string formattedLine = _formatter.Format(log);
                    outputWriter.WriteLine(formattedLine);
                }
                else
                {
                    problemsWriter.WriteLine(line);
                }
            }
        }
    }
}