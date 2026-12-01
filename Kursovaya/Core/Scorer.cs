namespace Kursovaya;

public class Scorer
{
    private const double PixelsPerPoint = 10.0;

    public double TotalHeight { get; private set; }
    public int CurrentScore { get; private set; }

    public event Action<int>? ScoreChanged;

    public void Reset()
    {
        TotalHeight = 0;
        CurrentScore = 0;
        ScoreChanged?.Invoke(CurrentScore);
    }

    public void AddHeight(double climbed)
    {
        if (climbed <= 0)
        {
            return;
        }

        TotalHeight += climbed;
        int newScore = (int)(TotalHeight / PixelsPerPoint);

        if (newScore > CurrentScore)
        {
            CurrentScore = newScore;
            ScoreChanged?.Invoke(CurrentScore);
        }
    }
}