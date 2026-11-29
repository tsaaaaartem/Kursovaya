namespace Kursovaya;

public class Scorer
{
    private const double DifficultyHalfPointHeight = 12000.0;
    private const double PixelsPerPoint = 10.0;
    private const double BoostJumpRatio = 0.65;
    private const double SameLevelTolerance = 10.0;
    private const int MaxMultiplier = 5;

    private readonly double _boostHeightThreshold;

    private double _scoreAccumulator;
    private double _startOriginY;
    private double _highestLandingHeight;

    public double TotalHeight { get; private set; }
    public int CurrentScore { get; private set; }
    public int Multiplier { get; private set; } = 1;
    
    public double NormalizedDifficulty =>
        TotalHeight <= 0 ? 0.0 : TotalHeight / (TotalHeight + DifficultyHalfPointHeight);

    public event Action<int>? ScoreChanged;
    public event Action<int>? MultiplierChanged;

    public Scorer(double maxJumpHeight)
    {
        _boostHeightThreshold = maxJumpHeight * BoostJumpRatio;
    }

    public void Reset(double startPlatformY)
    {
        TotalHeight = 0;
        _scoreAccumulator = 0;
        _startOriginY = startPlatformY;
        _highestLandingHeight = 0;
        CurrentScore = 0;
        Multiplier = 1;

        ScoreChanged?.Invoke(CurrentScore);
        MultiplierChanged?.Invoke(Multiplier);
    }

    public void AddHeight(double climbed)
    {
        if (climbed <= 0)
        {
            return;
        }

        TotalHeight += climbed;

        _scoreAccumulator += (climbed / PixelsPerPoint) * Multiplier;
        int newScore = (int)_scoreAccumulator;

        if (newScore > CurrentScore)
        {
            CurrentScore = newScore;
            ScoreChanged?.Invoke(CurrentScore);
        }
    }

    public void RegisterLanding(ILandable surface)
    {
        double currentLandingHeight = _startOriginY - surface.Hitbox.Top;
        double heightGain = currentLandingHeight - _highestLandingHeight;

        if (heightGain <= SameLevelTolerance)
        {
            UpdateMultiplier(1);
            return;
        }

        _highestLandingHeight = currentLandingHeight;

        if (heightGain > _boostHeightThreshold)
        {
            int newMultiplier = Math.Min(MaxMultiplier, Multiplier + 1);
            UpdateMultiplier(newMultiplier);
        }
    }

    private void UpdateMultiplier(int newMultiplier)
    {
        if (newMultiplier == Multiplier)
        {
            return;
        }

        Multiplier = newMultiplier;
        MultiplierChanged?.Invoke(Multiplier);
    }
}