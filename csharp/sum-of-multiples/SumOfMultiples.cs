public static class SumOfMultiples
{
    public static int Sum(IEnumerable<int> multiples, int max)
    {
        //create a list of all values between 1 and the max value
        //borrowed from eroul211's solution
        int[] availableMultiples = Enumerable.Range(1, max-1).ToArray(); 

        List<int> valuesToSum = [];
        foreach (var multiple in multiples.Where(x=>x != 0))
        {
            //get array of all multiples of the current value existing in the range
            int[] matchedMultiples = availableMultiples.Where(m=>m % multiple == 0).ToArray(); 
            
            //I could have combined the above line with this one, but prefer to keep them
            //separate for readability and debuggability
            valuesToSum.AddRange(matchedMultiples); 
        }

        //select all distinct values from the array that was built above, and sum those
        //values
        return valuesToSum.Distinct().Sum(x=>x); 
    }

}