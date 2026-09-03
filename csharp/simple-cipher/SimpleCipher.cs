using System.ComponentModel;
using System.Text;

public class SimpleCipher
{
    //for simplicity, instead of trying to "rotate" back into a single set of characters
    //and do character math, this string of two alphabets combined is a lot easier to work 
    //with

    private string _alphabet = "abcdefghijklmnopqrstuvwxyzabcdefghijklmnopqrstuvwxyz";

    public SimpleCipher()
    {
        Key = GenerateRandomKey(); 
    }

    public SimpleCipher(string key)
    {
        Key = key; 

        //this isn't very elegant but it ensures there are keys long enough to satisfy
        //the requirements of having a key of at least 100 characters. 
        while (Key.Length < 101)
            Key += key; 
    }


    public string Key { get; }

    private string GenerateRandomKey()
    {
        StringBuilder key = new StringBuilder(); 
        Random r = new Random(); 

        for (int i = 0; i < 100; i++)
        {
            key.Append((char)('a' + r.Next(0, 25))); 
        }

        return key.ToString(); 
    }

    public string Encode(string plaintext)
    {
        StringBuilder ciphertext = new StringBuilder(); 
        for (int pos = 0; pos < plaintext.Length; pos++)
        {
            //find initial offset = current character - 'a'
            var cipherOffset = (char)Key[pos] - (char)'a'; 

            //move forward in the alphabet the correct number of letters
            //and append to the result. 
            ciphertext.Append(_alphabet[(plaintext[pos]  - 'a') + cipherOffset]); 
        }
        
        return ciphertext.ToString(); 
    }

    public string Decode(string ciphertext)
    {
       StringBuilder plaintext = new StringBuilder(); 
        for (int pos = 0; pos < ciphertext.Length; pos++)
        {
            //find initial offset = current character - 'a'
            var cipherOffset = (char)Key[pos] - (char)'a'; 

            // add appropriate offset to plaintext char to get resulting output char 
            var alphabetPosition = _alphabet.LastIndexOf(ciphertext[pos]);    

            //index back to the correct decoded character and add to the result
            var cipherChar = _alphabet[alphabetPosition - cipherOffset]; 
            plaintext.Append(cipherChar); 
        }
        
        return plaintext.ToString();  
    }
}