using Task3.Formatters;
using Task3.LogParsers;
using Task3.Processors;

namespace Task3.Test;

public class LogFileProcessorTests
{
    [Fact]
    public void LogProcessor_CorrectAndInvalidLogs()
    {
        string tempDirectory = Path.Combine(
            Path.GetTempPath(),
            DateTime.Now.ToString("dd-MM-yyyy HHmmss"));

        Directory.CreateDirectory(tempDirectory);

        try
        {
            string inputFilePath = Path.Combine(tempDirectory, "input.txt");
            string outputFilePath = Path.Combine(tempDirectory, "output.txt");
            string problemsFilePath = Path.Combine(tempDirectory, "problems.txt");

            string correctInput1 =
                "10.03.2025 15:14:49.523 INFORMATION Версия программы: '3.4.0.48729'";

            string coorectInput2 =
                "2025-03-10 15:14:51.5882| INFO|11|MobileComputer.GetDeviceId| Код устройства: '@MINDEO-M40-D-410244015546'";

            string invalidInput =
                "2025-03-10 15:14:51.5882 INFO 11 MobileComputer.GetDeviceId Код устройства: '@MINDEO-M40-D-410244015546'";

            File.WriteAllLines(inputFilePath, new[]
            {
                correctInput1,
                coorectInput2,
                invalidInput
            });

            ComplexLogParser parser = new();
            LogFormatter formatter = new();
            LogProcessor processor = new(parser, formatter);

            processor.Process(inputFilePath, outputFilePath);

            string[] outputLogs = File.ReadAllLines(outputFilePath);
            string[] problemLogs = File.ReadAllLines(problemsFilePath);

            Assert.Equal(2, outputLogs.Length);
            Assert.Single(problemLogs);

            Assert.Equal(
                "10-03-2025\t15:14:49.523\tINFO\tDEFAULT\tВерсия программы: '3.4.0.48729'",
                outputLogs[0]);

            Assert.Equal(
                "10-03-2025\t15:14:51.5882\tINFO\tMobileComputer.GetDeviceId\tКод устройства: '@MINDEO-M40-D-410244015546'",
                outputLogs[1]);

            Assert.Equal(invalidInput, problemLogs[0]);
        }
        finally
        {
            if (Directory.Exists(tempDirectory))
            {
                Directory.Delete(tempDirectory, recursive: true);
            }
        }
    }
}
