using System.Runtime.CompilerServices;

public static class PlayAnalyzer
{       
        /// <summary>
        /// Dictionary of player numbers and positions
        /// </summary>
    private static readonly Dictionary<int, string> _positions = new()
    {
        {1, "goalie"}, 
        {2, "left back"},
        {3, "center back"},
        {4, "center back"},
        {5, "right back"},
        {6, "midfielder"},
        {7, "midfielder"},
        {8, "midfielder"},
        {9, "left wing"},
        {10, "striker"},
        {11, "right wing"},
    }; 

    //use a readonly string for this instead of hardcoding into logic
    private readonly static string _unknownPosition = "UNKNOWN"; 

    //given a shirt number between 1 and 11, return the position. 
    //if the shirt number is outside that range, return 
    // the "unknown" value
    public static string AnalyzeOnField(int shirtNum)
    {
        if (shirtNum < 1 || shirtNum > 11)
            return _unknownPosition; 

        return _positions[shirtNum]; 
    }

    public static string AnalyzeOffField(object report)
    {
        switch (report)
        {
            //int types are number of supporters at the match
            case int supporterCount:   
                return $"There are {supporterCount} supporters at the match."; 
            //string types are announcements to be repeated back
            case string announcement:
                return announcement; 
            //fouls are Foul objects which provide their own description
            case Foul foul:
                return foul.GetDescription(); 
            //injuries are Injury objects which provide their own description
            case Injury injury:
                return $"Oh no! {injury.GetDescription()} Medics are on the field."; 
            //incidents are Incident objects which provide their own description
            case Incident incident:
                return incident.GetDescription(); 
            //managers are Manager objects which provide their own description
            case Manager manager:
                return ManagerReport(manager); 
        }

        return string.Empty; 

    }

    //give a manager report, with club if available. 
    private static string ManagerReport(Manager report)
    {
        string clubInfo = report.Club == null ? string.Empty : $" ({report.Club})"; 

        return report.Name + clubInfo; 

    }
}
