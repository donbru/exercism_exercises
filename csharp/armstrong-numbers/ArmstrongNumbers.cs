using System.Globalization;
using System.Text.RegularExpressions;

public static class ArmstrongNumbers
{
    public static bool IsArmstrongNumber(int number)
    {
        //convert number to string, and find its length
        string strNum = number.ToString(); 
        var length = strNum.Length; 
        
        //running total
        int total = 0; 

        foreach (char c in strNum)
        {
            //find int value of character and raise it to the power of "length"
            int cNum = int.Parse(c.ToString());    
            total += (int)Math.Pow(cNum, length); 
        }

        return total == number; 
    }
}