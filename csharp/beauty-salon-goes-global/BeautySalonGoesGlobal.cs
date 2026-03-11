using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;

public enum Location
{
    NewYork,
    London,
    Paris
}

public enum AlertLevel
{
    Early,
    Standard,
    Late
}

public static class Appointment
{
    private static Dictionary<Location, TimeZoneInfo> _locationTimeZoneInfo = [];

    public static DateTime ShowLocalTime(DateTime dtUtc)
    {
        var tzi = TimeZoneInfo.Local; 
        //y m d h m s
        return  dtUtc + tzi.GetUtcOffset(dtUtc);  
    }

    public static DateTime Schedule(string appointmentDateDescription, Location location)
    {
        //gather time zone information for each of the three 
        // candidate time zones for the current OS
        GetAllLocationInfo(); 

        TimeZoneInfo currentTimeZoneInfo = _locationTimeZoneInfo[location]; 
        DateTime apptTime = DateTime.Parse(appointmentDateDescription, CultureInfo.GetCultureInfo("en-US"));
        
        //var apptTimeAdjusted = apptTime.AddHours(currentTimeZoneInfo.GetUtcOffset(apptTime).Hours);  
        var apptTimeAdjusted = apptTime.AddHours(currentTimeZoneInfo.BaseUtcOffset.Hours);  

        return apptTimeAdjusted; 

    }

    private static void GetAllLocationInfo()
    {
        var timeZones = TimeZoneInfo.GetSystemTimeZones(); 
        if (RuntimeInformation.OSDescription.Contains("Windows"))
        {
            _locationTimeZoneInfo[Location.NewYork] = timeZones.First(tz => tz.Id == "Eastern Standard Time"); 
            _locationTimeZoneInfo[Location.London] = timeZones.First(tz => tz.Id == "GMT Standard Time"); 
            _locationTimeZoneInfo[Location.Paris] = timeZones.First(tz => tz.Id == "W. Europe Standard Time"); 
        }
        else
        {
            _locationTimeZoneInfo[Location.NewYork] = timeZones.First(tz => tz.Id == "America/New_York"); 
            _locationTimeZoneInfo[Location.London] = timeZones.First(tz => tz.Id == "Europe/London"); 
            _locationTimeZoneInfo[Location.Paris] = timeZones.First(tz => tz.Id == "Europe/Paris"); 
        }
    }

    public static DateTime GetAlertTime(DateTime appointment, AlertLevel alertLevel)
    {
        throw new NotImplementedException("Please implement the (static) Appointment.GetAlertTime() method");
    }

    public static bool HasDaylightSavingChanged(DateTime dt, Location location)
    {
        throw new NotImplementedException("Please implement the (static) Appointment.HasDaylightSavingChanged() method");
    }

    public static DateTime NormalizeDateTime(string dtStr, Location location)
    {
        throw new NotImplementedException("Please implement the (static) Appointment.NormalizeDateTime() method");
    }
}
