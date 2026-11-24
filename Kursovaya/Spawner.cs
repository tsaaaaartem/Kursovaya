namespace Kursovaya;

public class Spawner
{
    private const double MinGapRatio = 0.35;
    private const double MaxGapRatio = 0.55;
    private const double MaxPairJumpRatio = 0.90;

    private readonly double _screenWidth;
    private readonly Random _random = new();

    private double _highestPlatformY;
    private double _lastGap;

    public Spawner(double screenWidth)
    {
        _screenWidth = screenWidth;
    }

    public void ShiftSpawnTrackers(double deltaY)
    {
        _highestPlatformY += deltaY;
    }

    public void CreateInitialPlatforms(double playerCenterX, double startPlatformY, List<Platform> target)
    {
        double startX = Math.Clamp(
            playerCenterX - Platform.DefaultWidth / 2.0,
            0,
            _screenWidth - Platform.DefaultWidth);

        target.Add(new Platform(startX, startPlatformY));
        _highestPlatformY = startPlatformY;
        _lastGap = 0;

        GeneratePlatformsAbove(target);
    }

    public void GeneratePlatformsAbove(List<Platform> target)
    {
        if (_highestPlatformY <= -40.0)
        {
            return;
        }

        double maxJump = Player.MaxJumpHeight;
        double minGap = maxJump * MinGapRatio;
        double maxGap = maxJump * MaxGapRatio;
        double maxPairGap = maxJump * MaxPairJumpRatio;

        while (_highestPlatformY > -40.0)
        {
            double currentMaxGap = Math.Clamp(maxPairGap - _lastGap, minGap, maxGap);
            double gap = minGap + _random.NextDouble() * (currentMaxGap - minGap);

            double nextY = _highestPlatformY - gap;
            double nextX = _random.NextDouble() * (_screenWidth - Platform.DefaultWidth);

            target.Add(new Platform(nextX, nextY));
            _highestPlatformY = nextY;
            _lastGap = gap;
        }
    }
}