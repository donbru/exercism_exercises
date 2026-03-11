public static class PhoneNumber
{
    private static readonly string _newYorkAreaCode = "212"; 
    private static readonly string _fakePrefixCode = "555"; 
    private static readonly char _phoneNumberSeparator = '-'; 
    public static (bool IsNewYork, bool IsFake, string LocalNumber) Analyze(string phoneNumber)
    {
        string[] components = phoneNumber.Split(_phoneNumberSeparator); 
        
        return (string.Equals(components[0], _newYorkAreaCode), 
            string.Equals(components[1], _fakePrefixCode),
            components[2]);  
    }

    public static bool IsFake((bool IsNewYork, bool IsFake, string LocalNumber) phoneNumberInfo)
    {
        return phoneNumberInfo.IsFake; 
    }
}
