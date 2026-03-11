public class RemoteControlCar
{
    //I changed the names of the class members, personal preference
    private int _batteryPercentage = 100;
    private int _distanceDrivenInMeters = 0;
    private string[] _sponsors = new string[0];
    private int _latestSerialNum = 0;

    public void Drive()
    {
        if (_batteryPercentage > 0)
        {
            _batteryPercentage -= 10;
            _distanceDrivenInMeters += 2;
        }
    }

    public void SetSponsors(params string[] sponsors)
    {
        _sponsors = sponsors; 
    }

    public string DisplaySponsor(int sponsorNum)
    {
        return _sponsors[sponsorNum]; 
    }

    public bool GetTelemetryData(ref int serialNum,
        out int batteryPercentage, out int distanceDrivenInMeters)
    {
        bool retValue = true; 

        if (_latestSerialNum > serialNum)
        {
            retValue = false; 
            batteryPercentage = -1; 
            distanceDrivenInMeters = -1; 
            serialNum = _latestSerialNum; 
        }
        else
        {
            batteryPercentage = _batteryPercentage; 
            distanceDrivenInMeters = _distanceDrivenInMeters;            
            _latestSerialNum = serialNum;
        }
 
        return retValue; 
    }

    public static RemoteControlCar Buy()
    {
        return new RemoteControlCar();
    }
}

public class TelemetryClient
{
    private RemoteControlCar _car;

    public TelemetryClient(RemoteControlCar car)
    {
        _car = car;
    }

    public string GetBatteryUsagePerMeter(int serialNum)
    {
        bool telemetryAvailable = _car.GetTelemetryData(ref serialNum, 
            out int batteryPercentage, out int distanceDrivenInMeters); 

        if (!telemetryAvailable || distanceDrivenInMeters == 0)
            return "no data"; 

        int batteryUsagePerMeter = (100 - batteryPercentage) / distanceDrivenInMeters; 
        return $"usage-per-meter={batteryUsagePerMeter}";  

    }
}
