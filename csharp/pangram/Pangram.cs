public static class Pangram
{
    /// <summary>
    /// Checks the input string to see if it's a pangram, a string that contains
    /// every letter (case-insensitive) between A and Z. 
    /// </summary>
    /// <param name="input">string to check</param>
    /// <returns>true if every letter exists in the input; false otherwise</returns>
    public static bool IsPangram(string input)
    {
        string lowerInput = input.ToLower(); 

        //loop through all characters - if can't find one, then it's not a pangram
        for (char c = 'a'; c <= 'z'; c++)
        {
            if (!lowerInput.Contains(c))
                return false; 
        }

        //got through all the letters, so it must be a pangram
        return true; 

    }
}
