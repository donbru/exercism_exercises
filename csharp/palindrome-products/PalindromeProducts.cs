
public static class PalindromeProducts
{
    //this enum is used to indicate whether we want the largest or smallest palindrome
    private  enum LimitOperation {largest, smallest}; 

    //dictionary holds the a product, and an array of all factors that determine that product
    private static Dictionary<int, List<(int, int)>> _products = []; 
    
    public static (int, IEnumerable<(int,int)>) Largest(int minFactor, int maxFactor)
        => FindLimitPalindrome(minFactor, maxFactor, LimitOperation.largest); 
    
    public static (int, IEnumerable<(int, int)>) Smallest(int minFactor, int maxFactor) 
        => FindLimitPalindrome(minFactor, maxFactor, LimitOperation.smallest);

    //find the upper or lower limit palindrome from the given min/max factors
    //if no such palindrome exists, throw an exception (per unit tests)
    private static (int, IEnumerable<(int, int)>) FindLimitPalindrome(int minFactor, int maxFactor, LimitOperation operation)
    {
        //create a dictionary of all palindromic products, including their min/max factors
        CreatePalindromicProductsCollection(minFactor, maxFactor);
        
        //if no palindromic products, throw an exception (per the unit tests)
        if (_products.Count == 0)
            throw new ArgumentException("no palindromic numbers here"); 

        //select the dictionary key that is the largest or smallest value, based on the request
        int selectedKey = (operation == LimitOperation.largest) ? 
            _products.MaxBy(tpl=>tpl.Key).Key : 
            _products.MinBy(tpl=>tpl.Key).Key; 

        //return the appropriate item from the palindromes dictionary
        return ((int, IEnumerable<(int, int)>))(selectedKey, _products[selectedKey]); 
    }

    private static void CreatePalindromicProductsCollection(int minFactor, int maxFactor)
    {
        _products.Clear(); 

        //loop through min and max factors, only using each pair once
        //e.g. don't calculate both (1, 2) and (2, 1)).
        //Check the resulting product to see if it's palindromic, and if so, add to dictionary
        for (int firstFactor = minFactor; firstFactor <= maxFactor; firstFactor++)
        {
            for (int secondFactor = firstFactor; secondFactor <= maxFactor; secondFactor++)
            {
                int product = firstFactor * secondFactor; 
                if (!IsPalindromeProduct(product))
                    continue; 

                //if product already exists from a different set of factors,
                //add this set of factors to the dictionary's element
                if (_products.TryGetValue(product, out List<(int, int)> lookupValue))
                {
                    lookupValue.Add((firstFactor, secondFactor)); 
                    _products[product] = lookupValue; 
                }
                else
                {   
                    //no other factors so far have this product, add a new element
                    //to the dictionary
                    _products[product] = [(firstFactor, secondFactor)];  
                }
            }
        }
    }

    //it's a palindrome if its string representation, and that string's reverse, are the same
    private static bool IsPalindromeProduct(int number)
    {
        return string.Equals(number.ToString(), Reverse(number)); 
    }
    
    //reversing a string - see the following article for inspiration for this method
    //https://stackoverflow.com/questions/228038/best-way-to-reverse-a-string/15111719#15111719
    private static string Reverse(int number)
    {
        char[] charArray = number.ToString().ToCharArray(); 
        Array.Reverse(charArray); 
        return new string(charArray); 
    }
}
