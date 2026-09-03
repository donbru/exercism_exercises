using System.Collections;
using System.Security.Cryptography.X509Certificates;

public static class Change
{
    public static int[] FindFewestCoins(int[] coins, int target)
    {
        //start with largest coin value 
        int [] usedCoins = []; 
        
        for (int coinLimitIndex = coins.Length - 1; coinLimitIndex > 0; coinLimitIndex--)
        {
            int [] iterationCoins = GetSmallestCoinCount(coins.Take(coinLimitIndex+1).ToArray(), target); 
            if (iterationCoins.Length == 0)
                continue; 

            if (iterationCoins.Length < usedCoins.Length || usedCoins.Length == 0)
                usedCoins = iterationCoins; 
        }
        
        return usedCoins; 

    }

    private static int[] GetSmallestCoinCount(int[] coins, int target)
    {
        List<int> usedCoins = []; 
        int remaining = target; 
        for (int coinIndex = coins.Length - 1; coinIndex >= 0 && remaining > 0 ; /*no operator here*/)
        {
            if (coins[coinIndex] <= remaining)
            {
                usedCoins.Add(coins[coinIndex]); 
                remaining -= coins[coinIndex]; 
            }
            else
                coinIndex--; 
        }

        if (remaining != 0)
            return new int[0]; 

        usedCoins.Reverse(); 
        return usedCoins.ToArray(); 
    }



}