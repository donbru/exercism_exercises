using System.Text;

public static class Acronym
{
    public static string Abbreviate(string phrase)
    {
        //keep letters and spaces out of phrase, after replacing 
        //hyphens with spaces
        string justLettersAndSpaces = new string([.. phrase.Replace('-', ' ')
            .Where(ch=>Char.IsLetterOrDigit(ch) || ch == ' ')]); 
        
        //split phrase into words, delimited by spaces
        string[] words = justLettersAndSpaces.ToUpper().Split([' ']); 
        
        //this will hold the final acronym
        StringBuilder acronym = new StringBuilder(); 

        foreach (string word in words)
        {
            // //if any words are just spaces, skip them. This is a special case for one of the tests.
            if (word.Trim().Length == 0)
                continue; 

            acronym.Append(word.Trim()[0]); 
        }

        return acronym. ToString(); 
    }
}