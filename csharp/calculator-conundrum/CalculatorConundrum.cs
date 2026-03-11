

public static class SimpleCalculator
{
    private static readonly List<string> _operations = ["+", "*", "/"]; 
    private static readonly string _divideByZeroResult = "Division by zero is not allowed."; 

    /// <summary>
    /// Performs an arithmetic operation on two operands, given an operator. 
    /// Throws exceptions in cases where the operator is not valid, or the operation isn't defined. 
    /// </summary>
    /// <param name="operand1">first operand for arithmetic operation</param>
    /// <param name="operand2">second operand for arithmetic operation</param>
    /// <param name="operation">arithmetic operation - see _operations variable for allowed values</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if operation is not one of the allowed operations</exception>
    /// <exception cref="ArgumentNullException">Thrown if operation is null</exception>
    /// <exception cref="ArgumentException">Thrown if operation is an empty string</exception>
    /// <returns>string with full text representation of the operation, e.g. "12 + 17 = 29"</returns>
    public static string Calculate(int operand1, int operand2, string? operation)
    {
        //validate the operation - ValidOperation() method might throw an exception
        if (!ValidOperation(operation))
            return string.Empty; 

        //if performing an illegal calcuation (e.g. divide by zero), return a message
        if (PerformingIllegalCalculation(operand1, operand2, operation, out string message))
            return message; 


        return PerformOperation(operand1, operand2, operation); 
    }

    /// <summary>
    /// Check if performing an illegal calculation. For now, the only illegal calculation is divide by zero, but 
    /// more may be added at a later time. 
    /// </summary>
    /// <param name="operand1"></param>
    /// <param name="operand2"></param>
    /// <param name="operation"></param>
    /// <param name="message">string.Empty if the calculation is legal; else a message explaining the illegal calculation</param>
    /// <returns></returns>
    private static bool PerformingIllegalCalculation(int operand1, int operand2, string? operation, out string message)
    {
        message = string.Empty; 

        //illegal calculation: dividing by zero
        if (string.Equals("/", operation) && operand2 == 0)
        {
            message = _divideByZeroResult;
            return true; 
        }

        return false; 
    }

    /// <summary>
    /// Perform an arithmetic calculation and return a string indicating the full equation.
    /// We assume at this point that the operation is valid, but we could check here also
    /// </summary>
    /// <param name="operand1">first operand (if division, this is the numerator)</param>
    /// <param name="operand2">second operand (if division, this is the denominator)</param>
    /// <param name="operation">arithmetic operation, such as "+" or "*"</param>
    /// <returns>string with full equation, e.g. "22 + 17 = 39"</returns>
    private static string PerformOperation(int operand1, int operand2, string? operation)
    {
        int operationResult = 0; 
        switch (operation)
        {
            case "+": 
                operationResult = operand1 + operand2; 
                break;
            case "/": 
                operationResult = operand1 / operand2; 
                break;
            case "*": 
                operationResult = operand1 * operand2; 
                break;

        }
        
        //format the equation into a string
        return $"{operand1} {operation} {operand2} = {operationResult}"; 
    }


    private static bool ValidOperation(string? operation)
    {
        //use C# shorthand syntax to throw on a condition
        //this could have been "if (null == operation) {throw...}
        ArgumentNullException.ThrowIfNull(operation);

        //if it's a known operation, return true. 
        if (_operations.Contains(operation))
            return true; 

        //an empty string for an operation is not valid, throw an exception
        if (string.Equals(operation, ""))
            throw new ArgumentException(nameof(operation), "operation cannot be empty");

        //at this point, all that's left are invalid operations, throw an exception
        throw new ArgumentOutOfRangeException(nameof(operation), "operation is not valid"); 
    }

}
