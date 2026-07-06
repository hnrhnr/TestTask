using Task3.Formatters;
using Task3.LogParsers;
using Task3.Processors;

ComplexLogParser parser = new();
LogFormatter formatter = new();
LogProcessor processor = new(parser, formatter);

string? inputFilePath;
string? outputFilePath;

if (args.Length != 2)
{
    Console.WriteLine($"Текущая папка: {Directory.GetCurrentDirectory()}");
    Console.WriteLine("Введите путь к входному файлу:");
    inputFilePath = Console.ReadLine();

    Console.WriteLine("Введите путь к выходному файлу:");
    outputFilePath = Console.ReadLine();
}
else
{
    inputFilePath = args[0];
    outputFilePath = args[1];
}

if (String.IsNullOrWhiteSpace(inputFilePath) 
    || String.IsNullOrWhiteSpace(outputFilePath))
{
    Console.WriteLine("Ошибка: некорректно указаны пути");
    return;
}

try
{
    processor.Process(inputFilePath, outputFilePath);
    Console.WriteLine("Обработка завершена");
}
catch (ArgumentException exception)
{
    Console.WriteLine($"Ошибка: {exception.Message}");
}
catch (FileNotFoundException exception)
{
    Console.WriteLine($"Ошибка: {exception.Message}");
}
catch (IOException exception)
{
    Console.WriteLine($"Ошибка работы с файлом: {exception.Message}");
}