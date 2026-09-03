using System.Collections;

public static class LineUp
{
    public static string Format(string name, int number)
    {
        string position; 
        string numStr = number.ToString(); 
        string numStrLastOne = numStr.Substring(numStr.Length - 1, 1); 
        
        //ensure that there are always at least two digits for later processing
        //take the last two digits if the number is greater than 9, or prefix
        //a zero to a single digit. 
        string numStrLastTwo = numStr.Length > 1 
            ? numStr.Substring(numStr.Length - 2, 2) 
            : "0" + numStrLastOne; 

        switch (number % 100)
        {
            case 11:  
            case 12: 
            case 13: 
                position = "th"; 
                break; 
            default: 
                switch (number %10)
                {
                    case 1: 
                        position = "st"; 
                        break; 
                    case 2: 
                        position = "nd"; 
                        break; 
                    case 3:
                        position = "rd"; 
                        break; 
                    default: 
                        position = "th"; 
                        break; 
                }
                break; 

        }

    return $"{name}, you are the {number}{position} customer we serve today. Thank you!"; 

    }
}
