using System.Collections.Concurrent;
using System.ComponentModel;

public static class Bob
{
    private static readonly string _sure = "Sure."; 
    private static readonly string _whoa = "Whoa, chill out!"; 
    private static readonly string _calmDown = "Calm down, I know what I'm doing!"; 
    private static readonly string _fine = "Fine. Be that way!"; 
    private static readonly string _whatever = "Whatever."; 

    // public static string Response(string statement)
    // {
        
    // }


    public static string Response(string statement)
    {
        //trim all leading and trailing whitespace
        string sanitizedStatement = Sanitize(statement); 

        //is the statement yelling, or a question? 
        bool isYelling = IsYelling(sanitizedStatement); 
        bool isQuestion = IsQuestion(sanitizedStatement); 
        bool isNonLetter = IsNonLetter(sanitizedStatement); 
        bool isWhiteSpace = IsAllWhiteSpace(sanitizedStatement); 
            
        if (isWhiteSpace)
           return _fine; 

        //if statement is yelling, respond based on whether
        //it's also a question
        if (isYelling)
        {
            if (isQuestion)
                return _calmDown; 
            else
                return _whoa; 
        }

        //it's a straight question, no yelling
        if (isQuestion)
            return _sure; 

        return _whatever; 
    }

    private static string Sanitize(string statement) => 
        new string([.. statement.Where(c => Char.IsLetter(c) || Char.IsNumber(c) || c == '?')]).Trim();

     //returns true if the statement is in all upper case
    // and is not a question; false otherwise
    private static bool IsYelling (string statement)
    {
        if (!ThereAreLetters(statement))
            return false; 

        return statement.Length > 1 && string.Equals(statement.ToUpper(), statement); 
    }

    //returns true if there is at least one letter in the parameter
    private static bool ThereAreLetters(string statement)
    {
        string onlyLetters = new string([.. statement.Where(c => Char.IsLetter(c))]).Trim();
        return onlyLetters.Length > 0; 
    }


    //returns true if the statement is a question, false otherwise
    private static bool IsQuestion(string statement)
    {
        if (statement.Length > 0)
            return statement[statement.Length - 1] == '?'; 

        return false; 
    }

    private static bool IsEmptyStatement(string statement)
    {
        return statement.Length == 0; 
    }

    private static bool IsNonLetter(string statement)
    {
        string lettersAndqm = new string(statement.Where(c=> Char.IsLetter(c) || c == '?').ToArray()); 
        if (string.Equals(lettersAndqm, statement))
            return false;

        return true; 
    }

    private static bool IsAllWhiteSpace(string statement)
    {
        string statementWhiteSpace = new string (statement.Where(c=> Char.IsWhiteSpace(c)).ToArray()); 
        return statementWhiteSpace.Length == statement.Length; 
        
    }

}