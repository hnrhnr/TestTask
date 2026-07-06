namespace Task3.Helpers
{
    public class LogLevelNormalizer
    {
        public static bool TryNormalize(string inputLevel, out string normalizedLevel)
        {
            normalizedLevel = string.Empty;

            if (string.IsNullOrWhiteSpace(inputLevel))
            {
                return false;
            }

            string level = inputLevel.Trim().ToUpperInvariant();

            switch (level)
            {
                case "INFORMATION":
                case "INFO":
                    normalizedLevel = "INFO";
                    return true;

                case "WARNING":
                case "WARN":
                    normalizedLevel = "WARN";
                    return true;

                case "ERROR":
                    normalizedLevel = "ERROR";
                    return true;

                case "DEBUG":
                    normalizedLevel = "DEBUG";
                    return true;

                default:
                    return false;
            }
        }
    }
}
