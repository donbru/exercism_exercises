public static class Leap
{
    public static bool IsLeapYear(int year)
    {
        //check the 400 year rule first
        if (year % 400 == 0)
            return true; 

        //now, anything divisible by 4 but not 100 will be leap
        if (year % 4 == 0 && year %100 != 0)
            return true; 

        return false; 
    }
}