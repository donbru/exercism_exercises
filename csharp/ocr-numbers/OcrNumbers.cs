using System.Collections;
using System.ComponentModel;
using System.Linq.Expressions;
using System.Text;

using Microsoft.VisualStudio.TestPlatform.CommunicationUtilities.ObjectModel;

using Xunit.Sdk;

public static class OcrNumbers
{

    //changed this to a dictionary in iteration 2
    private static readonly Dictionary<string, string> _validNumbers = new()
    {  
        {" _ | ||_|   ", "0"},
        {"     |  |   ", "1"},
        {" _  _||_    ", "2"},
        {" _  _| _|   ", "3"},
        {"   |_|  |   ", "4"},
        {" _ |_  _|   ", "5"},
        {" _ |_ |_|   ", "6"},
        {" _   |  |   ", "7"},
        {" _ |_||_|   ", "8"},
        {" _ |_| _|   ", "9"},
    };
    public static string Convert(string input)
    {
        //split input with newline as the delimiter
        List<string> rows = [.. input.Split("\n")]; 

        //there must be a multiple of 3 columns and 4 rows for input
        //to be valid. If it's not, throw an exception
        if (rows.Count % 4 != 0 || rows[0].Length % 3 != 0)
            throw new ArgumentException("input is not properly formed"); 
        
        return Translate(rows); 
    }

    /// <summary>
    /// This method takes a list of strings (rows) and loops through them, 
    /// pulling off "blocks" of  three columns and four rows, finding out which 
    /// number they represent, then going to the next three columns/four rows, etc.
    /// until it reaches the end. If there are more than 4 rows, it repeats
    /// the process with the next four rows until it runs out of rows
    /// </summary>
    /// <param name="rows">rows as determined by '\n' characters in the original input string</param>
    /// <returns>a string with numbers and optionally commas, depending on the format of the original input string</returns>
    private static string Translate(List<string> rows)
    {
        StringBuilder currentRowsToProcess = new StringBuilder();        
        StringBuilder resultingNumbers = new StringBuilder(); 

        //current column in each row being processed - this increments
        //by three as chunks of 3x4 are extracted to be translated
        int currentColumn = 0; 

        //pick off four rows at a time
        for (int charRow = 0; charRow < rows.Count; charRow += 4)
        {
            //each time four new rows are selected,
            //the column position goes back to 0
            currentColumn = 0; 

            if (charRow > 0)
                    resultingNumbers.Append(',');

            while (currentColumn < rows[0].Length)
            {
                currentRowsToProcess.Append(string.Concat(rows[charRow].AsSpan(currentColumn, 3), "\n"));             
                currentRowsToProcess.Append(string.Concat(rows[charRow + 1].AsSpan(currentColumn, 3), "\n"));             
                currentRowsToProcess.Append(string.Concat(rows[charRow + 2].AsSpan(currentColumn, 3), "\n"));             
                currentRowsToProcess.Append(string.Concat(rows[charRow + 3].AsSpan(currentColumn, 3), "\n"));             

                //convert the 3x4 block that was selected above
                resultingNumbers.Append(ConvertSingleBlock(currentRowsToProcess.ToString())); 
                
                //advance 3 columns - either hit the end, or prepare to process
                //the next three columns
                currentColumn += 3; 
                currentRowsToProcess.Clear(); 
            }
        }

        return resultingNumbers.ToString(); 
    } 

    //removed unnecessary string building logic in iteration 2
    private static string ConvertSingleBlock(string input)
    {
        //is there a match for this character's representation in the dictionary
        // of known characters? If so, return it. Otherwise, return "?"
        _validNumbers.TryGetValue(input.Replace("\n", ""), out string? match); 
        return match ?? "?";

    }
}