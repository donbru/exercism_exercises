public static class Strain
{
    //the instructions say to not use fancy methods. My first attempt 
    //at Keep() used Where. My first attempt at and Discard called Keep, 
    //and then looped through collection and kept anything that wasn't 
    //in the Keep results. 
    //
    //Checking on community solutions, I learned that predicate itself can be called
    //and that's the solution I think the instructions intended - don't use Where or Discard,
    //use the predicate directly to produce results. 
    public static IEnumerable<T> Keep<T>(this IEnumerable<T> collection, Func<T, bool> predicate)
    {
        List<T> results = []; 
        foreach (T element in collection)
        {
            if (predicate(element))
                results.Add(element); 
        }

        return results; 
    }

    public static IEnumerable<T> Discard<T>(this IEnumerable<T> collection, Func<T, bool> predicate)
    {
        List<T> results = []; 
        foreach (T element in collection)
        {
            if (!predicate(element))
                results.Add(element); 
        }

        return results; 
    }
}