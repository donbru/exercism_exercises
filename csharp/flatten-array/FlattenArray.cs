using System.Collections;
using System.IO.Pipelines;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Xml.Serialization;

public static class FlattenArray
{
    public static IEnumerable Flatten(IEnumerable input)
    {
        var result = new List<object>(); 

        foreach (object element in input)
        {
            //if element is null, continue
            if (element == null)
                continue; 

            //if a nested collection, send it back through this method recursively
            //probably other ways to do this
            if (element.GetType().ToString() == "System.Object[]")
            {
                if (((object[])element).Length != 0)
                {
                    //call this method recursively
                    var flatArray = Flatten((object[])element); 

                    //merge individual elements from result - can't just append the results
                    foreach (object flatObj in flatArray)
                        result.Add(flatObj); 
                }

                continue; 
            }
            
            result.Add(element); 
        }

        return result;
    }

}