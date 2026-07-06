using Task1;

Console.WriteLine("Выберите операцию:");
Console.WriteLine("1 — компрессия");
Console.WriteLine("2 — декомпрессия");

string? operation = Console.ReadLine();

Console.Write("Введите строку: ");
string? inputMessage = Console.ReadLine();

StringCompressor compressor = new();
try
{
    switch (operation)
    {
        case "1":
            Console.WriteLine(compressor.Compress(inputMessage));
            break;
    
        case "2":
            Console.WriteLine(compressor.Decompress(inputMessage));
            break;
    
        default:
            Console.WriteLine("Некорректно указан номер команды");
            break;
    }
}
catch (ArgumentException exception)
{
    Console.WriteLine($"Ошибка: {exception.Message}");
}