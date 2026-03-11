
public class Anagram(string baseWord)
{
    private string _baseWord = baseWord;

    public string[] FindAnagrams(string[] potentialMatches)
    {
        List<string> results = [];
 
        foreach (string pm in potentialMatches)
        {
            //a word can't be an anagram of itself
            if (pm.ToLower() == _baseWord.ToLower())
                continue; 

            //if lower-case strings alphabetized are the same, then it's an anagram
            if (AlphabetizeString(pm) == AlphabetizeString(_baseWord))
                results.Add(pm); 
        }

        return results.ToArray(); 
    }

    //alphabetize the given string
    private static string AlphabetizeString(string input)
    {
        return String.Concat(input.ToLower().OrderBy(c=>c));    
    }
}