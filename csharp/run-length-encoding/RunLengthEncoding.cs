using System.Text;

public static class RunLengthEncoding
{

    public static string Encode(string input)
    {
        char curLetter = 'z';  
        int curLetterCount = 0; 
        StringBuilder results = new StringBuilder(); 

        foreach (char letter in input)
        {
            //processing same letter as previous, increment count and continue
            if (curLetter == letter)
            {
                ++curLetterCount; 
                continue; 
            }    

            //if letter occurs more than once, output it and its count
            if (curLetterCount > 0)
                results.Append(GetEncodedSegment(curLetter, curLetterCount)); 

            //processing different letter from previous (or the start of the input)
            curLetter = letter; 
            curLetterCount = 1; 
        }

        //exited the loop, if there is more to output, do it now
        if (curLetterCount > 0)
            results.Append(GetEncodedSegment(curLetter, curLetterCount)); 

        return results.ToString(); 
    }

    //format a segment that's been encoded to properly include (or not include)
    //the number of characters, although with the character
    private static string GetEncodedSegment(char curLetter, int curLetterCount)
    {
        return $"{(curLetterCount == 1 ? "" : curLetterCount)}{curLetter}"; 
    }

    public static string Decode(string input)
    {
        StringBuilder curNum = new StringBuilder(); 
        StringBuilder result = new StringBuilder(); 

        //find digits in the string, when no digits, or digits turn to letters,
        //output the appropriate number of letters
        foreach (char curChar in input) {
            //build up the number of digits, if any, until we hit a letter...
            if (Char.IsDigit(curChar)) {
                curNum.Append(curChar); 
                continue; 
            }    

            result.Append(FormatResultSegment(curNum.ToString(), curChar)); 
            curNum.Clear(); 
        }

        return result.ToString(); 
    }

    //take a letter, and the count of that letter, and create a string
    //to output for the decoded value
    private static string FormatResultSegment(string curNum, char curChar) {
        
        //if character only appears once, curNum will be the empty string,
        //and we return the character
        if (String.IsNullOrEmpty(curNum))
            return Char.ToString(curChar); 
        
        StringBuilder result = new StringBuilder(); 

        int count = int.Parse(curNum); 
        
        //append the same letter curNum times and then return it
        for (int i = 0; i < count; i++)
        {
            result.Append(curChar); 
        }         

        return result.ToString(); 

    }
}
