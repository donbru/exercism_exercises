public class HighScores
{
    private List<int> _highScores; 

    public HighScores(List<int> list)
    {
        _highScores = list; 
    }

    public List<int> Scores()
    {
        return _highScores; 
    }

    public int Latest()
    {
        return _highScores.Last(); 
    }

    public int PersonalBest()
    {
        return _highScores.Max(); 
    }

    public List<int> PersonalTopThree()
    {
        //order the high scores descending, then take the first 3...
        return (List<int>)_highScores.OrderDescending().Take(3).ToList(); 
    }
}