
using System.Text;

public class Robot
{
    private string _name = string.Empty;

    //A HashSet of all robot names generated so far. Need to keep track in order to ensure that 
    //robots have unique names.
    private static HashSet<string> _nameSet = []; 

    public string Name => _name;

    //shorcut constructor - calls GenerateName() method to initially set the robot name
    public Robot() => GenerateName();


    //remove the current name from the list of used names, then generate a new one
    public void Reset()
    {   
        _nameSet.Remove(_name); 

        GenerateName(); 
    }

    public void GenerateName()
    {
        StringBuilder name = new StringBuilder(); 
        bool notUnique = true; 

        //while we don't have a unique name yet, keep generating a new name        
        while (notUnique) {
            name.Clear(); 

            //generate first two characters
            name.Append((char)('A' + new Random().Next(26))); 
            name.Append((char)('A' + new Random().Next(26))); 
        
            //generate a three-digit integer formatted into a string
            int numericPortion = new Random().Next(1, 1000); 
            name.Append($"{numericPortion:000}");

            //if this name is unique, then set the class property to this name and add it to the list of names.
            if (!_nameSet.Contains(name.ToString()))
            {
                _nameSet.Add(name.ToString()); 
                _name = name.ToString(); 
                notUnique = false; 
            }
        } 
    }
}