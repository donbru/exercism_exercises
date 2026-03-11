static class LogLine
{
    public static string Message(string logLine)
    {
        return logLine.Substring(logLine.IndexOf(' ') + 1).Trim(); 
    }

    public static string LogLevel(string logLine)
    {
        int endOfLevel = logLine.IndexOf(':'); 

        return logLine.Substring(1, endOfLevel-2).ToLower(); 
    }

    public static string Reformat(string logLine)
    {
        string message = Message(logLine); 
        string level = LogLevel(logLine); 
        string result = $"{message} ({level})"; 
        return result; 
    }
}
