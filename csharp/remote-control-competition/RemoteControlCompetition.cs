
//The interface for IRemoteControlCar
public interface IRemoteControlCar
{
    int DistanceTravelled {get;}
    void Drive(); 
}

public class ProductionRemoteControlCar : IRemoteControlCar, IComparable
{
    public int DistanceTravelled { get; private set; }
    public int NumberOfVictories { get; set; }

    public int CompareTo(object? obj)
    {
        return NumberOfVictories - ((ProductionRemoteControlCar)obj).NumberOfVictories; 
    }

    public void Drive()
    {
        DistanceTravelled += 10;
    }
}

public class ExperimentalRemoteControlCar : IRemoteControlCar
{
    public int DistanceTravelled { get; private set; }

    public void Drive()
    {
        DistanceTravelled += 20;
    }
}

public static class TestTrack
{
    public static void Race(IRemoteControlCar car)
    {
        car.Drive(); 
    }

    public static List<ProductionRemoteControlCar> GetRankedCars(ProductionRemoteControlCar prc1,
        ProductionRemoteControlCar prc2)
    {
        //use some switch syntax learned from "The Weather In Deather" exercise
        int diff = prc1.CompareTo(prc2); 
        return diff switch
        {
           _ when diff < 0 => [prc1, prc2],
           _ when diff == 0 => [prc1, prc2],
           _ when diff > 0 => [prc2, prc1],
           _ => [prc1, prc2]
        };
    }
}
