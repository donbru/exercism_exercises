using System.Text;

public static class RotationalCipher
{

    //See my iterations https://exercism.org/tracks/csharp/exercises/rotational-cipher

    public static string Rotate(string text, int shiftKey)
    {
        //shifting 0 or 26 results in the original string, by definition
        if (shiftKey == 0 || shiftKey == 26)
            return text; 

        StringBuilder result = new StringBuilder(); 
        
        foreach (char current in text)
        {
            if ((current >= 65 && current <= 90) || (current >= 97 && current <= 122))
                result.Append(RotateCharacter(current, shiftKey)); 
            else
                result.Append(current); 
        }

        return result.ToString(); 

    }

    private static char RotateCharacter(char current, int shiftKey)
    {
        if (current + shiftKey > 122)
            return (char)('A' + (char)((current + shiftKey) % 122));
        else if (current + shiftKey > 97) 
            return (char)('a' + (char)((current + shiftKey) % 90));

        
        return (char)((current + shiftKey));
    }
}