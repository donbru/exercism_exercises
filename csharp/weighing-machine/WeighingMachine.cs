class WeighingMachine
{
    public int Precision {get; private set;}

    private double _weight; 
    public double Weight {
        get 
        {
            return _weight;
        } 
        //set throws an exception if a negative weight is passed in
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(value)); 
            _weight = value; 
        }
    }

    public double TareAdjustment {get; set;} = 5.0; 
    
    public string DisplayWeight
    {
        get
        {
            double displayWeight = Weight - TareAdjustment; 
            return displayWeight.ToString($"F{Precision}") + " kg";    
        }
    }

    public WeighingMachine(int precision) => Precision = precision; 
}
