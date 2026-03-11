
//this is a global enum, which I would usually not do, 
//but it's required to pass the tests
enum LogLevel {
        Unknown = 0,
        Trace = 1,
        Debug = 2,
        Info = 4, 
        Warning = 5, 
        Error = 6, 
        Fatal = 42 
    }
static class LogLine
{
    //mapping the log levels to their string equivalents
    private readonly static Dictionary<string, LogLevel> logLevelDictionary
        = new Dictionary<string, LogLevel>
        {
        {"TRC", LogLevel.Trace},
        {"DBG", LogLevel.Debug},
        {"INF", LogLevel.Info},
        {"WRN", LogLevel.Warning},
        {"ERR", LogLevel.Error},
        {"FTL", LogLevel.Fatal},
        }; 
    
    //extract the log level of the given log line, and return it to the caller
    public static LogLevel ParseLogLevel(string logLine)
    {
        string level = GetLogLevel(logLine); 
        return logLevelDictionary.TryGetValue(level, out LogLevel value) ? value : LogLevel.Unknown; 
    }

    public static string OutputForShortLog(LogLevel logLevel, string message)
    {
        //cast the logLevel to integer to get its associated int value
        return $"{(int)logLevel}:{message}"; 
    }

    private static string GetLogLevel(string logLine)
    {
        return logLine.Substring(logLine.IndexOf('[') + 1, logLine.IndexOf(']') - 1); 
    }
}
