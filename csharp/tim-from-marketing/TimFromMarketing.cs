static class Badge
{
    /// <summary>
    /// Return a string for a name badge, subject to requirements
    /// If the id is null, don't print any id information; else print "[id] - "
    /// If department is null, print OWNER, else print value of department
    /// Always print the name
    /// Format the above with separating dashes as they appear
    /// </summary>
    public static string Print(int? id, string name, string? department)
    {
        //if null id, don't print anything in the ID section of the badge
        string idSection = (id == null) ? "" : $"[{id}] - ";   

        //if null department, it's the owner. Otherwise, use the given department name
        //edit from original submission: Using ?? notation
        string deptSection = department?.ToUpper() ?? "OWNER"; 

        return $"{idSection}{name} - {deptSection}"; 
    }
}
