
public struct CurrencyAmount
{
    private decimal amount;
    private string currency;

    public CurrencyAmount(decimal amount, string currency)
    {
        this.amount = amount;
        this.currency = currency;
    }

    // TODO: implement equality operators
    public static bool operator ==(CurrencyAmount amount1, CurrencyAmount amount2)
    {
        if (amount1.currency != amount2.currency)
            throw new ArgumentException(); 

        return amount1.amount == amount2.amount; 
    }

    public override readonly bool Equals(object? obj)
    {
        if (obj == null)
            throw new ArgumentException(); 

        if (currency != ((CurrencyAmount)obj).currency)
            throw new ArgumentException(); 

        return this == (CurrencyAmount)obj; 
    }

    //added GetHashCode because compiler was giving warning about having equality
    //operators but no GetHashCode() override
    public override readonly int GetHashCode()
    {
        return HashCode.Combine(amount, currency); 
    }

    //Equality operators
    public static bool operator !=(CurrencyAmount amount1, CurrencyAmount amount2)
    {
        if (amount1.currency != amount2.currency)
            throw new ArgumentException(); 

        return amount1.amount != amount2.amount; 
    }

    //Comparison operators
    public static bool operator > (CurrencyAmount amount1, CurrencyAmount amount2)
    {
        if (amount1.currency != amount2.currency)
            throw new ArgumentException(); 

        return amount1.amount > amount2.amount; 
    }
    
    public static bool operator < (CurrencyAmount amount1, CurrencyAmount amount2)
    {
        if (amount1.currency != amount2.currency)
            throw new ArgumentException(); 

        return amount1.amount < amount2.amount; 
    }
    
    //Arithmetic operators
    public static CurrencyAmount operator + (CurrencyAmount amount1, CurrencyAmount amount2)
    {
        if (amount1.currency != amount2.currency)
            throw new ArgumentException(); 

        return new CurrencyAmount(amount1.amount + amount2.amount, amount1.currency); 
    }
    
    public static CurrencyAmount operator - (CurrencyAmount amount1, CurrencyAmount amount2)
    {
        if (amount1.currency != amount2.currency)
            throw new ArgumentException(); 

        return new CurrencyAmount(amount1.amount - amount2.amount, amount1.currency); 
    }
    public static CurrencyAmount operator * (CurrencyAmount amount1, CurrencyAmount amount2)
    {
        if (amount1.currency != amount2.currency)
            throw new ArgumentException(); 

        return new CurrencyAmount(amount1.amount + amount2.amount, amount1.currency); 
    }

    public static CurrencyAmount operator / (CurrencyAmount amount1, CurrencyAmount amount2)
    {
        if (amount1.currency != amount2.currency)
            throw new ArgumentException(); 

        return new CurrencyAmount(amount1.amount / amount2.amount, amount1.currency); 
    }

    //https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/user-defined-conversion-operators
    public static implicit operator double(CurrencyAmount amount1)
    {
        return (double)amount1.amount;
    }

    public static implicit operator decimal(CurrencyAmount amount1)
    {
        return amount1.amount; 
    }

}
