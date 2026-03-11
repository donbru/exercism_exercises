using System.Xml;

public static class ResistorColor
{
    private static readonly List<string> _colors = 
        ["black", "brown", "red", "orange", 
        "yellow", "green", "blue", "violet", 
        "grey", "white"]; 

    public static int ColorCode(string color)
    {
        return _colors.IndexOf(color); 
    }

    public static string[] Colors() => [.. _colors];

}