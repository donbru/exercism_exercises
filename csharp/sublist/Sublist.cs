using System.Text;

public enum SublistType
{
    Equal,
    Unequal,
    Superlist,
    Sublist
}

//This solution is not really what the exercise had in mind. I convert the 
//incoming lists into strings and then compare them. 
//However, this works, so I'm going to add this as an iteration and then go
//back and work on it from a more pure point of view. I need the practice
//for all types of solutions. 
public static class Sublist
{
    public static SublistType Classify<T>(List<T> list1, List<T> list2)
        where T : IComparable
    {
        //if empty lists, they are equal
        if (list1.Count == 0 && list2.Count == 0)
            return SublistType.Equal; 

        //if first list is empty, it's a sublist of the second
        if (list1.Count == 0 && list2.Count > 0)
            return SublistType.Sublist; 

        //if second list is empty, the first is a superlist of the second
        if (list1.Count > 0 && list2.Count == 0)
            return SublistType.Superlist; 

        //convert the lists to space-delimited strings
        string list1ToString = ConvertCollectionToString(list1); 
        string list2ToString = ConvertCollectionToString(list2); 

        //compare the strings - if equal...
        if (list1ToString == list2ToString)
            return SublistType.Equal; 

        //if first list contains the second (and they're not equal)
        //the first is a superlist of the second
        if (list1ToString.Contains(list2ToString))
            return SublistType.Superlist; 

        //if the second string contains the first (and they're not equal)
        //the first is a sublist of the second
        if (list2ToString.Contains(list1ToString))
            return SublistType.Sublist; 

        //if none of the above conditions hold, the lists are unequal
        return SublistType.Unequal; 
    }

    //create a space-delimited string out of the incoming list
    private static string ConvertCollectionToString<T>(List<T> input)
        where T: IComparable
    {
        StringBuilder result = new StringBuilder(); 
        for (int i = 0; i < input.Count; i++)
            result.Append(input[i].ToString() + " "); 
            
        return result.ToString(); 
    }
}