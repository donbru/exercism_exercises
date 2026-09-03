public static class Series
{
    public static string[] Slices(string numbers, int sliceLength)
    {
        if (!ValidParameters(numbers, sliceLength))
            throw new ArgumentException("invalid parameters"); 

        List<string> substrings = []; 

        //starting at the 0th position, move forward until there are only sliceLength 
        //characters remaining in the input string numbers
        for (int starting = 0; starting <= numbers.Length - sliceLength; starting++)
        {
            //record the substring of sliceLength characters at the current position. 
            substrings.Add(numbers.Substring(starting, sliceLength)); 
        }

        return [.. substrings]; 

    }

    //Invalid parameters: 
    //- numbers is empty
    //- sliceLength is less than 1
    //- sliceLength is more than length of numbers
    private static bool ValidParameters(string numbers, int sliceLength)
    {
        if (sliceLength > numbers.Length ||
            sliceLength < 1 ||
            numbers.Length == 0)
            {
                return false; 
            }

        return true; 
    }
}