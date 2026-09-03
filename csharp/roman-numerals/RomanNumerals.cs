using System.Text;

//Iteration 1: Hardcoded values, string lookups based on value for the 1000s,
//100s, 10s, and 1s in the given value
public static class RomanNumeralExtension
{
    private static readonly Dictionary<int, string> rnDictionary = new()

    {
        {0, ""},

        {1, "I"},
        {2, "II"},
        {3, "III"},
        {4, "IV"},
        {5, "V"},
        {6, "VI"},
        {7, "VII"},
        {8, "VIII"},
        {9, "IX"},

        {10, "X"},
        {20, "XX"},
        {30, "XXX"},
        {40, "XL"},
        {50, "L"},
        {60, "LX"},
        {70, "LXX"},
        {80, "LXXX"},
        {90, "XC"},

        {100, "C"},
        {200, "CC"},
        {300, "CCC"},
        {400, "CD"},
        {500, "D"},
        {600, "DC"},
        {700, "DCC"},
        {800, "DCCC"},
        {900, "CM"},

        {1000, "M"},
        {2000, "MM"},
        {3000, "MMM"},
    };

    public static string ToRoman(this int value)
    {
        StringBuilder result = new StringBuilder(); 

        //find value for 1000s, 100s, 10s, and 1s
        List<int> segments = Segment(value);
        result.Append(rnDictionary[segments[0]]);
        result.Append(rnDictionary[segments[1]]);
        result.Append(rnDictionary[segments[2]]);  
        result.Append(rnDictionary[segments[3]]); 

        return result.ToString(); 
    }

    //create an array of values for the 1000s, 100s, 10s, 1s
    //these will be used to look up Roman Numeral values in the dictionary later
    private static List<int> Segment(int value)
    {
        List<int> segments = []; 
        //find out how many 1000s, then multiply by 1000 to get the 1000s value
        //do the same for 100s and 10s. 
        segments.Add((value / 1000) * 1000); 
        segments.Add(((value % 1000) / 100) * 100); 
        segments.Add(((value % 100 )/ 10) * 10); 
        segments.Add(value % 10); 

        return segments; 
    }
}