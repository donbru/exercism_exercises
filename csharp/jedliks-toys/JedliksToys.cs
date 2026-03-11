class RemoteControlCar
{

    private int _metersDriven = 0; 
    //no need to keep track of battery
    //we can always get battery level by checking _metersDriven

    private const int _topBatteryLevel = 100; 
    private const int _driveDistance = 20; 
    private const string _batteryEmptyMessage = "Battery empty"; 

    public static RemoteControlCar Buy()
    {
        //initialize meters driven. Battery level is always inferred from this. 
        return new RemoteControlCar(); 
    }

    public RemoteControlCar()
    {
        _metersDriven = 0; 
    }

    public string DistanceDisplay()
    {
        return $"Driven {_metersDriven} meters"; 
    }

    public string BatteryDisplay()
    {
        if (BatteryLevel() == 0)
            return _batteryEmptyMessage; 

        return $"Battery at {BatteryLevel()}%"; 
    }

    private int BatteryLevel()
    {
        return _topBatteryLevel - (_metersDriven / _driveDistance); 
    }

    public void Drive()
    {
        if (BatteryLevel() == 0)
            return; 

        _metersDriven += 20; 
    }
}
