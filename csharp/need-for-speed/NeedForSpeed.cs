class RemoteControlCar
{
    private int _speed = 0; 
    private int _batteryDrainRate = 0; 
    private int _distanceDriven = 0; 
    private int _batteryLevel = 100; 
    
    public RemoteControlCar(int speed, int batteryDrain)
    {
        _speed = speed; 
        _batteryDrainRate = batteryDrain; 
    }
    
    public bool BatteryDrained()
    {
        return _batteryLevel < _batteryDrainRate; 
    }

    public int DistanceDriven()
    {
        return _distanceDriven; 
    }

    public void Drive()
    {
        //out of battery, or driving would deplete battery past 0
        if (_batteryLevel <= 0 ||
            _batteryLevel - _batteryDrainRate < 0)
            return;

        //decrement the battery level and increment the distance driven
        _batteryLevel -= _batteryDrainRate; 
        _distanceDriven += _speed; 
    }

    public static RemoteControlCar Nitro()
    {
        return new RemoteControlCar(50, 4); 
    }
}

class RaceTrack(int trackDistance)
{
    //the following is shorthand for creating a constructor 
    // with one parameter called trackDistance
    private int _trackDistance = trackDistance;

    public bool TryFinishTrack(RemoteControlCar car)
    {
        //don't go anywhere if battery already drained
        if (car.BatteryDrained())
            return false; 

        car.Drive(); 
        
        //can keep driving until the battery level is at or below 0
        while (!car.BatteryDrained())
        {
            car.Drive();
            
            //if made it around the track, return true
            if (car.DistanceDriven() >= _trackDistance)    
                return true;         
        }

        //ran out of battery before finishing, return false
        return false; 
    }
}
