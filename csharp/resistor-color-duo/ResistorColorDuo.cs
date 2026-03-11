using System.Reflection.Metadata;

public static class ResistorColorDuo
{
    //dictionary of band colors and their numeric values
    private static readonly Dictionary<string, int> colorValues = new Dictionary<string, int>
    {
        {"black", 0},
        {"brown", 1},
        {"red", 2},
        {"orange", 3}, 
        {"yellow", 4}, 
        {"green", 5}, 
        {"blue", 6}, 
        {"violet", 7}, 
        {"grey", 8}, 
        {"white", 9}
    };

    //declare the multiplier for the first band here instead of hardcoding it later
    private static readonly int _firstBandMultiplier = 10; 

    public static int Value(string[] colors)
    {
        return  _firstBandMultiplier * colorValues[colors[0]] + colorValues[colors[1]]; 
    }
}
