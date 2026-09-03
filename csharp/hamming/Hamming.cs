public static class Hamming
{
    public static int Distance(string firstStrand, string secondStrand)
    {
        //strands must be the same length, otherwise, throw an exception
        if (firstStrand.Length != secondStrand.Length)
            throw new ArgumentException("strands must be the same length"); 

        //the total distance between strands
        int distanceCounter = 0; 

        //compare each character in one strand to the corresponding character in the other,
        //increment the distanceCounter if they are different. 
        for (int i = 0; i < firstStrand.Length; i++)
        {
            if (firstStrand[i] != secondStrand[i])
                ++distanceCounter; 
        }

        return distanceCounter; 
    }
}