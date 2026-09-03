public static class Isogram
{
    public static bool IsIsogram(string word)
    {
        //lowercase everything, remove spaces and hyphens, 
        //as they are not processed.
        //Tests indicate that only letters, spaces, and hyphens will be passed, 
        //but if that requirement were to change in the future, 
        //this method would need to be changed. 
        string modifiedWord = word.ToLower().Replace(" ", "").Replace("-", ""); 

        //get distinct characters from the modified word - if
        //all characters are unique, the length of that result
        //will equal the length of the modified word.
        return modifiedWord.Distinct().Count() == modifiedWord.Length; 
    }
}
