static class AssemblyLine
{
    private static int IdealProductionRate() => 221; 

    private static Dictionary<int, double> _successRates = new Dictionary<int, double> {
        {0, 0.0},
        {1, 1.0},
        {2, 1.0},
        {3, 1.0},
        {4, 1.0},
        {5, 0.9},
        {6, 0.9},
        {7, 0.9},
        {8, 0.9},
        {9, .80},
        {10, .77}

    };

    public static double SuccessRate(int speed)
    {
        if (!ValidSpeed(speed)) 
            return 0.00; 
            
        return _successRates[speed]; 
    }
    
    public static double ProductionRatePerHour(int speed)
    {
        return speed * IdealProductionRate() * SuccessRate(speed);  
    }

    public static int WorkingItemsPerMinute(int speed)
    {
        return (int)(ProductionRatePerHour(speed) / 60.0); 
    }

    private static bool ValidSpeed(int speed)
    {
        return speed >= 0 && speed <= 10;
    }
}
