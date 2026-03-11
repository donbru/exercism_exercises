using System.Text;

using Microsoft.Testing.Platform.Extensions.Messages;

public static class CryptoSquare
{
    //Normalize plain text as indicated in instructions - letters and numbers only
    //remove spaces
    public static string NormalizedPlaintext(string plaintext)
    {
        StringBuilder sb = new StringBuilder(); 

        //append characters to the output string if they are valid
        foreach (char c in plaintext.ToLower())
        {
            if ((c >= 'a' && c <= 'z') || (c >= '0' && c <= '9'))
            {
                sb.Append(c); 
            }
        }
        
        return sb.ToString(); 
    }

    //this method is never called and there are no instructions about implementing it
    public static IEnumerable<string> PlaintextSegments(string plaintext)
    {
        throw new NotImplementedException("You need to implement this method.");
    }

    //this method is never called and there are no instructions about implementing it
    public static string Encoded(string plaintext)
    {
        throw new NotImplementedException("You need to implement this method.");
    }

    /// <summary>
    /// Given a plaintext string, follow directions to morph it into a 2-dimensional array
    /// of strings, and then process that array for the desired output
    /// </summary>
    /// <param name="plaintext">Plain text string to be converted to the cipher text</param>
    /// <returns>a formatted string - see tests and instructions for details</returns>
    public static string Ciphertext(string plaintext)
    {
        //normalize the output - remove invalid characters, remove spaces
        string normalizedInput = NormalizedPlaintext(plaintext); 

        //find the column sizes needed to follow the instructions and create a "rectangle"
        DetermineRectangleSize(normalizedInput, out int columnCount, out int rowCount); 

        //build the initial rows and columns per instructions
        string[] intermediateResults = BuildInitialRectangle(normalizedInput, columnCount, rowCount); 

        //build the final output string based on the rectangular text found in the array
        //of strings produced in the previous step
        string finalResults = BuildFinalString(intermediateResults);     

        return finalResults; 
    }

    /// <summary>
    /// Given an array of characters, parse through them to provide an output string
    /// of the correct format. This basically goes "down" columns and pulls out 
    /// characters to put into the final string. See requirements for more details. 
    /// </summary>
    /// <param name="intermediateValues">An array of strings in a "rectangular" shape</param>
    /// <returns></returns>
    private static string BuildFinalString(string[] intermediateValues)
    {
        //if there's nothing to process, return empty string. 
        if (intermediateValues == null || intermediateValues.Length == 0)
            return string.Empty; 

        StringBuilder finalString = new StringBuilder(); 
        int colCount = intermediateValues[0].Length; 

        //column by column, take the character out of row/col and 
        //append it to the output string
        for (int col = 0; col < colCount; col++)
        {
            for (int row = 0; row < intermediateValues.Length; row++)
            {
                finalString.Append(intermediateValues[row][col]); 
            }
        
            //if not on the last column, add a space to separate the string segments
            if (col + 1 < colCount)
            {
                finalString.Append(' ');
            }
        }  

         return finalString.ToString();
    }  


    /// <summary>
    /// Taking the normalized input, and the desired row and column dimensions, make
    /// a "rectangle" of characters out of the normalized input
    /// </summary>
    /// <param name="normalizedInput"></param>
    /// <param name="columnCount"></param>
    /// <param name="rowCount"></param>
    /// <returns></returns>
    private static string[] BuildInitialRectangle(string normalizedInput, int columnCount, int rowCount)
    {
        StringBuilder[] results = new StringBuilder[rowCount]; 
        int niPositionIndex = 0; 
        for (int row = 0; row < rowCount; row++)
        {
            for (int col = 0; col < columnCount; col++)
            {
                if (results[row] == null)
                    results[row] = new StringBuilder(); 

                if (niPositionIndex > normalizedInput.Length - 1)
                    results[row].Append(' '); 
                else
                    results[row].Append(normalizedInput[niPositionIndex++]); 
            }
        }

        return CreateStringArrayFromStringBuilderArray(results); 
    }


    //converts an array of StringBuilder objects to strings, there is probably a better way to
    //do this. 
    private static string[] CreateStringArrayFromStringBuilderArray(StringBuilder[] sbArray)
    {
        string[] result = new string[sbArray.Length]; 
        for (int index = 0; index < sbArray.Length; index++)
            result[index] = sbArray[index].ToString(); 

        return result; 
    }

    /// <summary>
    /// Following the rules, determine the dimensions of the virtual rectangle that will house the 
    /// characters from the input text. See requirements for details. 
    /// </summary>
    /// <param name="normalizedInput">normalized input to process</param>
    /// <param name="columnCount">out parameter containing the calculated column count</param>
    /// <param name="rowCount">out parameter containing the calculated row count</param>
    /// <returns></returns>
    private static void DetermineRectangleSize(string normalizedInput, out int columnCount, out int rowCount)
    {
        //figure out columns and row count; start with square root of 
        //the text length value and go from there
        int sqrt = (int)(Math.Floor(Math.Sqrt(normalizedInput.Length))); 
        columnCount = sqrt; 
        rowCount = sqrt; 

        if (columnCount * rowCount == normalizedInput.Length)
            return; 

        //length of normalized input is not a square, adjust column and row to find the right 
        //dimensions for the encoded rectangle. 
        //start with the lowest possible column value, and work up until this
        //finds a row that meets the requirements. That will be the column with the 
        //lowest value that satisfies the requirement. 
        for (int col = columnCount; col < columnCount + 4; col++)
        {
            for (int row = rowCount - 1; row < rowCount + 4; row++)
            {
                //three conditions for column/row count calculation:
                if ((row * col >= normalizedInput.Length) &&
                    (col >= row) &&
                    (col - row <= 1))
                {
                    columnCount = col; 
                    rowCount = row; 
                    return;                     
                }
            }
        }    

    }

}