using System.Text;

public static class Identifier
{
    public static string Clean(string identifier)
    {
        //if passed an empty string, return an empty string
        if (string.Empty == identifier)
            return identifier; 

        //start with the input parameter as the output, and modify as necessary
        string retValue = identifier; 

        //the requirements indicate that a series of 
        // steps will take place, here they are in order
        retValue = ReplaceSpacesWithUnderscores(retValue); 

        retValue = ReplaceCtrlCharactersWithCTRL(retValue); 

        retValue = ConvertKebabToCamelCase(retValue); 
        
        retValue = OmitNonLetters(retValue); 

        retValue = OmitGreekLowerCaseLetters(retValue);

        return retValue; 
               
    }

    /// <summary>
    /// Step 1: Replace spaces with underscores
    /// </summary>
    /// <param name="identifier"></param>
    /// <returns></returns>
    private static string ReplaceSpacesWithUnderscores(string identifier)
    {
        return identifier.Replace(' ', '_'); 
    }

    /// <summary>
    /// Step 2: Replace the control character with the string "CTRL"
    /// </summary>
    /// <param name="identifier"></param>
    /// <returns></returns>
    private static string ReplaceCtrlCharactersWithCTRL(string identifier)
    {
        return identifier.Replace("\0", "CTRL");  
    }

    /// <summary>
    /// Step 3: Convert Kebab (a-b-c) case with camelCase
    /// </summary>
    /// <param name="identifier"></param>
    /// <returns></returns>
    private static string ConvertKebabToCamelCase(string identifier)
    {
        StringBuilder retValue = new(); 
        for (int i = 0; i < identifier.Length; i++)
        {
            if (identifier[i] == '-')
            {
                ++i; 
                retValue.Append(identifier[i].ToString().ToUpper()); 
            }
            else
            {
                retValue.Append(identifier[i]); 
            }
        } 

        return retValue.ToString();   
    }

    /// <summary>
    /// Step 4: remove non-letters (note: "letters" also includes underscore 
    /// for the purposes of this exercise, per discussion on forums and to satisfy
    /// unit tests
    /// </summary>
    /// <param name="identifier"></param>
    /// <returns></returns>
    private static string OmitNonLetters(string identifier)
    {
        StringBuilder retValue = new StringBuilder(); 
        foreach (char c in identifier)
        {
            if (Char.IsLetter(c) || c == '_')
                retValue.Append(c); 
        } 

        return retValue.ToString(); 
    }

    /// <summary>
    /// Step 5: Remove lowercase Greek letters (alpha - omega, inclusive)
    /// </summary>
    /// <param name="identifier"></param>
    /// <returns></returns>
    private static string OmitGreekLowerCaseLetters(string identifier)
    {
        StringBuilder retValue = new StringBuilder(); 
        foreach (char c in identifier)
        {
            if (!(c >= 'α' && c <= 'ω'))
                retValue.Append(c); 
        } 

        return retValue.ToString(); 
    }
}
