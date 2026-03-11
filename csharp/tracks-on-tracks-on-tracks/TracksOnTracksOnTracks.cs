public static class Languages
{
    public static List<string> NewList()
    {
        return new List<string>(); 
    }

    public static List<string> GetExistingLanguages()
    {
      return ["C#", "Clojure", "Elm"];  
    }

    public static List<string> AddLanguage(List<string> languages, string language)
    {
        if (languages == null)
            throw new ArgumentException("languages parameter cannot be null"); 
        
        if (string.IsNullOrEmpty(language))
            throw new ArgumentException("language parameter must not be empty or null"); 

        languages.Add(language); 

        return languages; 
    }

    public static int CountLanguages(List<string> languages)
    {
        if (languages == null)
            throw new ArgumentException("languages parameter cannot be null"); 
        
        return languages.Count(); 
    }

    public static bool HasLanguage(List<string> languages, string language)
    {
        if (languages == null)
            throw new ArgumentException("languages parameter cannot be null"); 
        
        if (string.IsNullOrEmpty(language))
            throw new ArgumentException("language parameter must not be empty or null"); 

        return languages.Contains(language); 
    }

    public static List<string> ReverseList(List<string> languages)
    {
        languages.Reverse(); 
        return languages; 
    }

    public static bool IsExciting(List<string> languages)
    {
        if (languages == null)
            throw new ArgumentException("languages parameter cannot be null"); 

        if (languages.Count < 1)
            return false; 

        return ((languages[0] == "C#") || 
            (languages[1] == "C#" && (languages.Count == 2 || languages.Count == 3)));

    }

    public static List<string> RemoveLanguage(List<string> languages, string language)
    {
        
        
        if (string.IsNullOrEmpty(language))
            throw new ArgumentException("language parameter must not be empty or null"); 

        if (!HasLanguage(languages, language))
            return languages; 

        languages.Remove(language); 
        return languages; 
    }

    public static bool IsUnique(List<string> languages)
    {
        //use the built-in Distinct method and create a list from it
        var distinctValues = languages.Distinct().ToList(); 
        
        //if one or more  values were not unique, the Distinct list's count will 
        //be different from the input list's count
        if (distinctValues.Count != languages.Count)
            return false; 

        return true; 
    }
}
