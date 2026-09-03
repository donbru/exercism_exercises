public static class NucleotideCount
{
    private static char[] _nucleotides = ['A', 'C', 'G', 'T']; 

    public static IDictionary<char, int> Count(string sequence)
    {
        //check for invalid nucleotides, throw exception if found
        if (sequence.Any(x => (!_nucleotides.Contains(x))))
            throw new ArgumentException("invalid character in sequence"); 
        
        //get count of each nucleotide and return the dictionary of same
        Dictionary<char, int> nucleotideCounts = []; 
        foreach (char nucleotide in _nucleotides)
        {
            nucleotideCounts[nucleotide] = sequence.Count(c=>c == nucleotide); 
        }

        return nucleotideCounts; 
    }
}