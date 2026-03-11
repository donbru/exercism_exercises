using System.Net.Http.Headers;
using System.Net.Security;
using Microsoft.VisualStudio.TestPlatform.Common.Utilities;

public static class DialingCodes
{
    /// <summary>
    /// Creates an empty dictionary with data types int and string
    /// </summary>
    /// <returns>an empty dictionary</returns>
    public static Dictionary<int, string> GetEmptyDictionary()
    {
        return new Dictionary<int, string>(); 
    }

    /// <summary>
    /// Get a pre-created dictionary with values indicated in the requirements
    /// </summary>
    /// <returns>a dictionary with default values</returns>
    public static Dictionary<int, string> GetExistingDictionary()
    {
        return new Dictionary<int, string> { 
            {1, "United States of America"}, 
            {55, "Brazil"}, 
            {91, "India"}
            }; 
    }

    /// <summary>
    /// Add a pair <paramref name="countryCode"/>, <paramref name="countryName"/> to an empty dictionary
    /// </summary>
    /// <returns>Modified dictionary</returns>
    public static Dictionary<int, string> AddCountryToEmptyDictionary(int countryCode, string countryName)
    {
        var retVal = GetEmptyDictionary();  
        retVal.Add(countryCode, countryName); 
        return retVal; 
    }

    /// <summary>
    /// Add a countrycode/countryName pair to an existing dictionary
    /// Requirements do not indicate to check first to see if the country already exists, this method
    /// does that. 
    /// </summary>
    /// <param name="existingDictionary"></param>
    /// <param name="countryCode"></param>
    /// <param name="countryName"></param>
    /// <returns>Dictionary that was either modified per the parameters, or the same as passed
    /// if there were no changes to make.</returns>
    public static Dictionary<int, string> AddCountryToExistingDictionary(
        Dictionary<int, string> existingDictionary, int countryCode, string countryName)
    {
        existingDictionary.TryAdd(countryCode, countryName); 

        //Alternate code: check to see if country code is not in the dictionary
        // if (!existingDictionary.ContainsKey(countryCode))
        // {
        //     //not in the dictionary - add it
        //     existingDictionary.Add(countryCode, countryName);     
        // }
        
        return existingDictionary; 
    }

    /// <summary>
    /// returns the country name for the given country code if it exists in <paramref name="existingDictionary"/>
    /// Otherwise, return an empty string
    /// </summary>
    /// <param name="existingDictionary"></param>
    /// <param name="countryCode"></param>
    /// <returns>Country name for the specified <paramref name="countryCode"></returns>
    public static string GetCountryNameFromDictionary(
        Dictionary<int, string> existingDictionary, int countryCode)
    {
        //if country exists, return the country name
        if (existingDictionary.ContainsKey(countryCode))
            return existingDictionary[countryCode]; 

        //default - return empty string
        return string.Empty; 
    }
    
    /// <summary>
    /// Returns true if <paramref name="countryCode"/> exists in <paramref name="existingDictionary"/>
    /// Otherwise, returns false
    /// </summary>
    /// <param name="existingDictionary"></param>
    /// <param name="countryCode"></param>
    /// <returns></returns>
    public static bool CheckCodeExists(Dictionary<int, string> existingDictionary, int countryCode)
    {
        return existingDictionary.ContainsKey(countryCode); 
    }

    /// <summary>
    /// If an entry for <paramref name="countryCode"/> exists in <paramref name="existingDictionary"/>
    /// update it with the given <paramref name="countryName"/>. 
    /// If an entry for <paramref name="countryCode"/> does not exist, return the dictionary as is.
    /// </summary>
    /// <param name="existingDictionary"></param>
    /// <param name="countryCode"></param>
    /// <param name="countryName"></param>
    /// <returns></returns>
    public static Dictionary<int, string> UpdateDictionary(
        Dictionary<int, string> existingDictionary, int countryCode, string countryName)
    {
        if (!existingDictionary.ContainsKey(countryCode))
        {
            return existingDictionary; 
        }
            
        existingDictionary[countryCode] = countryName; 

        return existingDictionary; 
    }

    /// <summary>
    /// Remove entry for <paramref name="countryCode"/> from <paramref name="existingDictionary"/>
    /// If it doesn't exist, nothing will happen, no need to check for existence first.
    /// </summary>
    /// <param name="existingDictionary"></param>
    /// <param name="countryCode"></param>
    /// <returns></returns>
    public static Dictionary<int, string> RemoveCountryFromDictionary(
        Dictionary<int, string> existingDictionary, int countryCode)
    {
        existingDictionary.Remove(countryCode); 
        return existingDictionary; 
    }

    /// <summary>
    /// Return the longest country name found in <paramref name="existingDictionary"/>
    /// If no entries in the dictionary, return 0; 
    /// There's probably a one-line way to do this, I need to brush up 
    /// </summary>
    /// <param name="existingDictionary"></param>
    /// <returns></returns>
    /// <exception cref="NotImplementedException"></exception>
    public static string FindLongestCountryName(Dictionary<int, string> existingDictionary)
    {
        if (existingDictionary.Count == 0)
            return string.Empty; 
        
        //Solution 1: looping through all entries
        // string longestCountryName = string.Empty; 
        // foreach (KeyValuePair<int, string> country in existingDictionary)
        // {
        //     if (country.Value.Length > longestCountryName.Length)
        //     {
        //         longestCountryName = country.Value; 
        //     }
        // }
        //return longestCountryName; 

        //Solution 2: LINQ MaxBy 
        var maxLengthValue = existingDictionary.MaxBy(kvp=>kvp.Value.Length); 
        return maxLengthValue.Value; 

    }
}