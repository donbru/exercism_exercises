
public class FacialFeatures
{
    public string EyeColor { get; }
    public decimal PhiltrumWidth { get; }

    public FacialFeatures(string eyeColor, decimal philtrumWidth)
    {
        EyeColor = eyeColor;
        PhiltrumWidth = philtrumWidth;
    }

    public override bool Equals(object? obj)
    {
        if (obj == null)
            return false; 

        return obj.GetHashCode() == GetHashCode(); 
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(EyeColor, PhiltrumWidth); 
    }
}

public class Identity
{
    public string Email { get; }
    public FacialFeatures FacialFeatures { get; }

    public Identity(string email, FacialFeatures facialFeatures)
    {
        Email = email;
        FacialFeatures = facialFeatures;
    }
    public override bool Equals(object? obj)
    {
        if (obj == null)
            return false; 

        return obj.GetHashCode() == GetHashCode(); 
    }
    public override int GetHashCode()
    {
        return HashCode.Combine(Email, FacialFeatures); 
    }
}

public class Authenticator
{
    private HashSet<Identity> _identityHashSet = []; 
    
    //I prefer to have this defined here rather than in the IsAdmin method. 
    private readonly Identity _adminIdentity = new("admin@exerc.ism", new FacialFeatures("green", 0.9m)); 

    public static bool AreSameFace(FacialFeatures faceA, FacialFeatures faceB)
    {
        return faceA.Equals(faceB); 
    }

    public bool IsAdmin(Identity identity)
    {
        return identity.Equals(_adminIdentity); 
    }

    public bool Register(Identity identity)
    {
        return _identityHashSet.Add(identity); 
    }

    public bool IsRegistered(Identity identity)
    {
        return _identityHashSet.Contains(identity); 
    }
    public static bool AreSameObject(Identity identityA, Identity identityB)
    {
        //for the purposes of this check, Equals is not enough, and checking the HashCode
        //is not enough to say whether the two objects are references to the same object
        //per the instructions
        return ReferenceEquals(identityA, identityB) && identityA.Equals(identityB); 
    }
}
