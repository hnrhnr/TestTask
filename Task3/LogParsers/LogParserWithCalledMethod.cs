using System.Globalization;
using Task3.Helpers;
using Task3.Objects;

namespace Task3.LogParsers
{
    public class LogParserWithCalledMethod : ILogParser
    {
        public bool TryParse(string logMessage, out LogRecord? log)
        {
            log = null;

            if (string.IsNullOrWhiteSpace(logMessage))
            {
                return false;
            }

            string[] logFields = logMessage.Split('|', 5);

            if (logFields.Length != 5)
            {
                return false;
            }

            string inputDateTime = logFields[0].Trim();
            string inputLevel = logFields[1].Trim();
            string inputMethod = logFields[3].Trim();
            string inputMessage = logFields[4].Trim();

            string[] dateTimeSeparated = inputDateTime.Split(
                ' ', 
                2,
                StringSplitOptions.RemoveEmptyEntries);
            
            if (dateTimeSeparated.Length != 2) 
            { 
                return false; 
            }

            string inputDate = dateTimeSeparated[0];
            string inputTime = dateTimeSeparated[1];

            if (!DateTime.TryParseExact(
                inputDate,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime date))
            {
                return false;
            }

            if (!DateTime.TryParseExact(
                inputTime,
                "HH:mm:ss.ffff",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out _))
            {
                return false;
            }

            if (!LogLevelNormalizer.TryNormalize(inputLevel, out string normalizedLevel))
            {
                return false;
            }

            string calledMethod;

            if (string.IsNullOrWhiteSpace(inputMethod))
            {
                calledMethod = "DEFAULT";
            }
            else
            {
                calledMethod = inputMethod;
            }

            // Взят формат даты из шаблона выходного файла, не примера
            log = new LogRecord
            {
                Date = DateOnly.FromDateTime(date)
                    .ToString("dd-MM-yyyy", CultureInfo.InvariantCulture),
                Time = inputTime,
                Level = normalizedLevel,
                CalledMethod = calledMethod,
                Message = inputMessage
            };

            return true;
        }
    }
}
