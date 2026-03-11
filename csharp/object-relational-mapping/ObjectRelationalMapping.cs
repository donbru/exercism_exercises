public class Orm : IDisposable
{
    private Database _database;

    public Orm(Database database)
    {
        _database = database;
    }

    public void Begin()
    {
        try
        {
        _database.BeginTransaction(); 
        }
        catch (InvalidOperationException)
        {
            _database.Dispose();  
        }
    }

    public void Write(string data)
    {
        try
        {
        _database.Write(data); 
        }
        catch (InvalidOperationException)
        {
            _database.Dispose(); 
        }
    }

    public void Commit()
    {
        try
        {
        _database.EndTransaction(); 
        }
        catch (InvalidOperationException)
        {
            _database.Dispose(); 
        }
    }

    public void Dispose()
    {
        _database.Dispose();     
    }

}
