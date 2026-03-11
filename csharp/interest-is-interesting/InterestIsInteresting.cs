using System.Reflection.Metadata;

static class SavingsAccount
{
    //define the interest rates to be used below. 
    private const float negBalanceRate = (float)3.213; 
    private const float posLt1000Rate = (float)0.5; 
    private const float pos1K5KRate = (float)1.621;
    private const float posGt5kRate = (float)2.475;

    /// <summary>
    /// calculate the interest rate based on the balance. See spec for details
    /// </summary>
    /// <param name="balance">account balance</param>
    /// <returns>calculated interest rate, based on the balance</returns>
    public static float InterestRate(decimal balance)
    {
        //balance less than 0.00
        if (balance < (decimal)0.00)
            return negBalanceRate; 

        //balance less than 1K
        if (balance < (decimal)1000.0)
            return posLt1000Rate; 
        
        //balance gte 5000.00
        if (balance >= (decimal)5000.0)
            return posGt5kRate; 

        //all that's left is gte 1K and lt 5K, return its rate
        return pos1K5KRate; 
    }

    /// <summary>
    /// return the interest on a given balance
    /// ensuring that all values are decimal will help with rounding and tests
    /// for later steps
    /// </summary>
    /// <param name="balance"></param>
    /// <returns>interest on the given balance</returns>
    public static decimal Interest(decimal balance) =>
        (decimal)(balance * ((decimal)InterestRate(balance) / 100.0m)); 
    
    /// <summary>
    /// Calculate the total of the balance plus the interest it incurs after one year
    /// </summary>
    /// <param name="balance"></param>
    /// <returns>balance + interest for a given year</returns>
    public static decimal AnnualBalanceUpdate(decimal balance) =>
        balance + Interest(balance); 
        
    /// <summary>
    /// compute how many years of adding interest to a given balance it will 
    /// take to reach a target balance
    /// </summary>
    /// <param name="balance"></param>
    /// <param name="targetBalance"></param>
    /// <returns>number of years to reach the target balance</returns>
    public static int YearsBeforeDesiredBalance(decimal balance, decimal targetBalance)
    {
        int yearsToReachTarget = 0; 
        decimal runningBalance = balance; 
        while (runningBalance < targetBalance)
        {
            runningBalance = AnnualBalanceUpdate(runningBalance); 
            ++yearsToReachTarget;
        }

        return yearsToReachTarget; 
    }
}
