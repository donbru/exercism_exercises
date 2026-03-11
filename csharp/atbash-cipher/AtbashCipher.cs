using System.IO.Compression;
using System.Text;

public static class AtbashCipher
{
    private static readonly List<char> _alphabet =
    [
        'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h', 'i', 'j', 'k', 'l', 'm', 
    'n', 'o', 'p', 'q', 'r', 's', 't', 'u', 'v', 'w', 'x', 'y', 'z'
    ]; 

    //length of chunks to break encoded value into before returning
    private static readonly int _chunkLength = 5; 
        
    //operation for encode and encode are the same. 
    //call ToLower to get it ready, and then 
    // * replace characters
    // * keep numbers
    // * ignore any other character
     private static string CipherOperation(string inputValue)
    {
        StringBuilder output = new StringBuilder(); 
        foreach (char c in inputValue.ToLower())
        {
            if (Char.IsLetter(c))
            {
                output.Append(_alphabet[25 - _alphabet.IndexOf(c)]); 
            }
            else if (Char.IsNumber(c))
            {
                output.Append(c); 
            }
        }            

        return output.ToString(); 
   
    }

    public static string Decode(string encodedValue) =>
        CipherOperation(encodedValue);

   public static string Encode(string plainValue) =>
        SplitBaseEncoding(CipherOperation(plainValue)); 

    //given a string that's been encoded, break it into 5-character
    //chunks and separate them with a space. 
     private static string SplitBaseEncoding(string encodedString)
    {
        var chunks = encodedString.Chunk(_chunkLength).Select(x=>new String(x)).ToArray(); 
        
        StringBuilder spacedOutChunks = new StringBuilder(); 
        foreach (string chunk in chunks)
        {
            spacedOutChunks.Append(chunk + " "); 
        }

        return spacedOutChunks.ToString().Trim(); 
    }
}
