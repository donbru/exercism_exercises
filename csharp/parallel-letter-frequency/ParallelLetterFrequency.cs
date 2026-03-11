using System.Collections.Concurrent;
using System.Diagnostics;
using System.Text;

public static class ParallelLetterFrequency
{
    /// <summary>
    /// Given an array of text strings, find the frequency of all characters,
    /// case insensitive and return a collection of dictionaries of same. 
    /// See tests for examples. 
    /// Non-letters should be ignored. 
    /// </summary>
    /// <param name="texts"></param>
    /// <returns></returns>
    /// <exception cref="NotImplementedException"></exception>
    public static async Task<Dictionary<char, int>> Calculate(IEnumerable<string> texts)
    {

        var result = new ConcurrentDictionary<char, int>(); 

        Parallel.ForEach(texts, curString =>
        {
            foreach (char c in curString)
            {
                if (!Char.IsLetter(c))
                    continue;

                char lowerC = Char.ToLower(c); 
                
                result[lowerC] = result.TryGetValue(lowerC, out var value) ? value + 1 : 1;
            }
        });

        return result.OrderBy(item=>item.Key).ToDictionary<char, int>(); 

     }
        

        // //from solutions posted on Exercism, this works
        // return texts
        //     .AsParallel() //can be removed and the results are the same, but slower
        //     .SelectMany(t => t.ToLower())
        //     .Where(char.IsLetter)
        //     .GroupBy(l => l)
        //     .ToDictionary(l => l.Key, l => l.Count());



    //     var charCountDictionary = new Dictionary<char, int>(); 

    //     StringBuilder sb = new StringBuilder(); 
    //     //there must be a way to append strings that are in a collection
    //     string result = String.Join("", texts); 
    //     result = String.Concat(result.ToLower().OrderBy(c=>c));

    //     foreach (char c in result)
    //     {
    //         if (!Char.IsLetter(c))
    //             continue; 

    //         charCountDictionary[c] = charCountDictionary.TryGetValue(c, out var value) ? value + 1 : 1;
    //     }

    //     return charCountDictionary;
    // }


     

}