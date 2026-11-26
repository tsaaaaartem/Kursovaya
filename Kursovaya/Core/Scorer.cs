namespace Kursovaya;

public class Scorer
{
    private const double PixelsPerPoint = 10.0;
    private const double BoostJumpRatio = 0.65;
    private const double SameLevelTolerance = 10.0;
    private const int MaxMultiplier = 5;

    private readonly double _boostHeightThreshold;

    private double _scoreAccumulator;
    private double _startOriginY;
    private double _lastLandingHeight;
    
    public double TotalHeight { get; private set; }
    public int CurrentScore { get; private set; }
    public int Multiplier { get; private set; } = 1;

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
        _lastLandingHeight = 0;
        CurrentScore = 0;
        Multiplier = 1;

        ScoreChanged?.Invoke(CurrentScore);
        MultiplierChanged?.Invoke(Multiplier);
    }

    public void AddHeight(double shiftY)
    {
        if (shiftY <= 0)
        {
            return;
        }

        TotalHeight += shiftY;

        _scoreAccumulator += (shiftY / PixelsPerPoint) * Multiplier;
        int newScore = (int)_scoreAccumulator;

        if (newScore > CurrentScore)
        {
            CurrentScore = newScore;
            ScoreChanged?.Invoke(CurrentScore);
        }
    }

    public void RegisterLanding(Platform platform)
    {
        double currentLandingHeight = TotalHeight + (_startOriginY - platform.Y);
        double heightGain = currentLandingHeight - _lastLandingHeight;
        _lastLandingHeight = currentLandingHeight;
        
        if (heightGain <= SameLevelTolerance)
        {
            UpdateMultiplier(1);
            return;
        }
        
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