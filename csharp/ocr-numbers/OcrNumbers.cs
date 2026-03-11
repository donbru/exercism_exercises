using System.Collections;
using System.Linq.Expressions;
using System.Text;

using Microsoft.VisualStudio.TestPlatform.CommunicationUtilities.ObjectModel;

using Xunit.Sdk;

public static class OcrNumbers
{
    //list of valid numbers and the characters that are found to make them up
    private static readonly List<Tuple<string, string>> _validNumbers =
    [
        new Tuple<string, string> ("0", " _ | ||_|   "),
        new Tuple<string, string> ("1", "     |  |   "),
        new Tuple<string, string> ("2", " _  _||_    "),
        new Tuple<string, string> ("3", " _  _| _|   "),
        new Tuple<string, string> ("4", "   |_|  |   "),
        new Tuple<string, string> ("5", " _ |_  _|   "),
        new Tuple<string, string> ("6", " _ |_ |_|   "),
        new Tuple<string, string> ("7", " _   |  |   "),
        new Tuple<string, string> ("8", " _ |_||_|   "),
        new Tuple<string, string> ("9", " _ |_| _|   "),
    ];

    public static string Convert(string input)
    {
        //Todo: check for valid input, size-wise
        
        //split into characters and lines
        return SplitIntoLinesAndChars(input); 
    }

    private static string SplitIntoLinesAndChars(string input)
    {
        //how many groups of 4 lines are there? There will be 
        // (n * 4) - 1 newlines in the input string. 
        List<string> rows = [.. input.Split("\n")]; 

        if (rows.Count % 4 != 0 || rows[0].Length % 3 != 0)
            throw new ArgumentException("input is not properly formed"); 
        
        return ParseRows(rows); 
    }

    /// <summary>
    /// This method takes a list of strings (rows) and loops through them, 
    /// pulling off "blocks" of  three columns and four rows, finding out which 
    /// number they represent, then going to the next three columns/four rows, etc.
    /// until it reaches the end. If there are more than 4 rows, it starts the same process with 
    /// the next four rows until it runs out of rows
    /// </summary>
    /// <param name="rows">rows as determined by '\n' characters in the original input string</param>
    /// <returns>a string with numbers and optionally commas, depending on the format of the original input string</returns>
    private static string ParseRows(List<string> rows)
    {
        StringBuilder currentRowsToProcess = new StringBuilder();        
        StringBuilder resultingNumbers = new StringBuilder(); 

        int charPosition = 0; 

        for (int charRow = 0; charRow < rows.Count; charRow += 4)
        {
            charPosition = 0; 

            if (charRow > 0)
                    resultingNumbers.Append(',');

            while (charPosition < rows[0].Length)
            {
                 

                currentRowsToProcess.Append(string.Concat(rows[charRow].AsSpan(charPosition, 3), "\n"));             
                currentRowsToProcess.Append(string.Concat(rows[charRow + 1].AsSpan(charPosition, 3), "\n"));             
                currentRowsToProcess.Append(string.Concat(rows[charRow + 2].AsSpan(charPosition, 3), "\n"));             
                currentRowsToProcess.Append(string.Concat(rows[charRow + 3].AsSpan(charPosition, 3), "\n"));             

                resultingNumbers.Append(ConvertRows(currentRowsToProcess.ToString())); 
                currentRowsToProcess.Clear(); 
                charPosition += 3; 
            }
        }

        return resultingNumbers.ToString(); 
    } 

    private static string ConvertRows(string input)
    {



        return ConvertSingleBlock(input); 
    }


    private static string ConvertSingleBlock(string input)
    {
        StringBuilder result = new StringBuilder(); 
        foreach (char inputChar in input)
        {
            switch (inputChar)
            {
                case ' ':
                case '_':
                case '|':
                    result.Append(inputChar); 
                     break; 
                case '\n':
                    //ignore newline
                    break;
                default:
                    //invalid character
                    break; 
            }
        }

        //is there a match for this character's representation in the list of known
        //characters? If so, return it. Otherwise, return "?"
        Tuple<string, string>? match = _validNumbers.FirstOrDefault(num=>num.Item2.Equals(result.ToString())); 
        if (match == null)
            return "?"; 
        
        return match.Item1; 
    }
}