using System.IO.Pipelines;
using System.Runtime.CompilerServices;

public static class AllYourBase
{
    public static int[] Rebase(int inputBase, int[] inputDigits, int outputBase)
    {
        //throw an exception under certain conditions defined by the tests
        //see method comment for details
        if (!ValidInputDigits(inputBase, inputDigits, outputBase))
            throw new ArgumentException("Invalid input");

        //early return if there's nothing to do 
        if (NothingToDoWithInput(inputBase, inputDigits, outputBase))
            return inputDigits;

        //special case defined by tests: if length of inputDigits == 0, return [0]
        if (inputDigits.Length == 0) 
            return [0]; 

        //convert the inputDigits to base 10, given the inputBase
        int base10DigitsFrom = ConvertFrom(inputBase, inputDigits);

        //convert base 10 to the outputBase and return an array of the digits
        return ConvertTo(outputBase, base10DigitsFrom);
    }

    //returns true if no need to process input (inputbase == outputbase, or single digit 0)
    private static bool NothingToDoWithInput(int inputBase, int[] inputDigits, int outputBase)
    {
        if (inputBase == outputBase ||
            inputDigits.Length == 1 && inputDigits[0] == 0)
            return true;

        return false;
    }

    //per tests, throw an exception if: 
    //  only 0; 
    //  digits include negative number; 
    //  input or outputBase < 2
    private static bool ValidInputDigits(int inputBase, int[] inputDigits, int outputBase)
    {
        if (inputBase < 2  || 
            outputBase < 2 || 
            inputDigits.Any(x => x < 0) ||
            inputDigits.Any(x => x >= inputBase))
            return false;

        return true;
    }

    private static int ConvertFrom(int sourceBase, int[] digits)
    {
        int result = 0;

        //move right to left through the digits (index n, n-1, ... 3, 2, 1, 0)
        // and simultaneously increment power (power = 0, 1, 2, 3...) 
        // to determine the integer value of the incoming digits
        for (int digitIndex = digits.Length - 1, power = 0;
            digitIndex >= 0; power++, digitIndex--)
        {
            //add the digit times the sourceBase raised to the given power
            result += digits[digitIndex] * (int)Math.Pow(sourceBase, power);
        }

        return result;
    }

    //I struggled to get the right combination of mod/divide in my initial
    //attempts and eventually borrowed a solution found on Stack Overflow as shown below.
    //https://stackoverflow.com/questions/686847/base-convert-in-net
    private static int[] ConvertTo(int targetBase, int input)
    {
        List<int> results = [];

        while (input >= targetBase)
        {
            int m = input % targetBase;
            results.Insert(0, m);
            input /= targetBase;
        }

        //add final amount (zero exponent) to array
        results.Insert(0, input);

        return results.ToArray();
    }

    // Create an array from a list of numbers
    // Source - https://stackoverflow.com/a/4580330
    //Posted by Guffa, modified by community. See post 'Timeline' for change history
    //Retrieved 2026-07-23, License - CC BY-SA 2.5
    public static int[] intToArray(int num)
    {
        List<int> numbers = new List<int>();
        do
        {
            numbers.Insert(0, num % 10);
            num /= 10;
        } while (num > 0);

        return numbers.ToArray();
    }

}