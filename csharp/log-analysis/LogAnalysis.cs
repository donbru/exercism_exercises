

public static class LogAnalysis
{
    public static string SubstringAfter (this string logMessage, string baseString)
    {
        int index = logMessage.IndexOf(baseString) + baseString.Length;  
        return logMessage[index..];     
    }

     public static string SubstringBetween (this string logMessage, string startString, string endString)
    {
        int startStringIndex = logMessage.IndexOf(startString) + startString.Length; 
        int endStringIndex = logMessage.IndexOf(endString); 

        return logMessage[startStringIndex..endStringIndex];  
    }
    
    public static string Message (this string logMessage)
    {
        return SubstringAfter(logMessage, ": "); 
    }
 
    public static string LogLevel (this string logMessage)
    {
        return SubstringBetween(logMessage, "[", "]"); 
    }

}