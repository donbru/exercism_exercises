static class Appointment
{
    /// <summary>
    /// Parse the string form of a date and return a DateTime object containing the same information
    /// </summary>
    /// <param name="appointmentDateDescription"></param>
    /// <returns>DateTime object containing date time information from <paramref name="appointmentDateDescription"/></returns>
    public static DateTime Schedule(string appointmentDateDescription)
    {
        return DateTime.Parse(appointmentDateDescription);  
    }

    /// <summary>
    /// Determine if the current date and time is a future date/time from the given date
    /// </summary>
    /// <param name="appointmentDate"></param>
    /// <returns></returns>
    public static bool HasPassed(DateTime appointmentDate)
    {
        return DateTime.Now > appointmentDate; 
    }

    /// <summary>
    /// Checks to see if appointment is at or later than noon, and before 6:00 pm (1800 hours)
    /// </summary>
    /// <param name="appointmentDate"></param>
    /// <returns>true if an afternoon appointment, false otherwise</returns>
    public static bool IsAfternoonAppointment(DateTime appointmentDate)
    {
        var hour = appointmentDate.Hour; 
        return (hour >= 12 && hour < 18); 
    }

    /// <summary>
    /// Create an appointment reminder using a string description of the provided date
    /// </summary>
    /// <param name="appointmentDate">Date to convert to a string</param>
    /// <returns>An appointment reminder</returns>
    public static string Description(DateTime appointmentDate)
    {
        // alternate 1
        // string dateAndTime = appointmentDate.ToString("M/d/yyyy h:mm:ss");
        // string ampm = IsAfternoonAppointment(appointmentDate) ? "PM" : "AM"; 
        // return $"You have an appointment on {dateAndTime} {ampm}."; 

        //alternate 2
        return $"You have an appointment on {appointmentDate}."; 
    }

    /// <summary>
    /// Get this year's anniversary date - September 15
    /// </summary>
    /// <returns>A DateTime object containing September 15 of the current year</returns>
    public static DateTime AnniversaryDate()
    {
        return new DateTime(DateTime.Now.Year, 9, 15); 
    }
}
