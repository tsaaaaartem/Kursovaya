namespace Kursovaya;

public sealed record PlatformSpawnRule(double Weight, Func<double, double, Platform> Factory);

public class Spawner
{
    private const double MinGapRatio = 0.34;
    private const double MaxGapRatio = 0.56;
    private const double MaxPairJumpRatio = 0.90;
    private const double SpawnMarginAboveCamera = 40.0;

    private readonly double _screenWidth;
    private readonly double _maxJumpHeight;
    private readonly Random _random = new();
    private readonly List<PlatformSpawnRule> _rules;
    private readonly double _totalWeight;

    private double _highestPlatformY;
    private double _lastGap;

    public Spawner(
        double screenWidth,
        double maxJumpHeight,
        IEnumerable<PlatformSpawnRule>? rules = null)
    {
        _screenWidth = screenWidth;
        _maxJumpHeight = maxJumpHeight;
        _rules = rules?.ToList() ?? CreateDefaultRules();
        _totalWeight = _rules.Sum(rule => rule.Weight);
    }

    public void Reset()
    {
        _highestPlatformY = 0;
        _lastGap = 0;
    }

    public void CreateInitialPlatforms(
        double playerCenterX,
        double startPlatformY,
        double cameraTopY,
        List<Platform> target)
    {
        Reset();

        double startX = Math.Clamp(
            playerCenterX - Platform.DefaultWidth / 2.0,
            0,
            _screenWidth - Platform.DefaultWidth);

        target.Add(new StandardPlatform(startX, startPlatformY));
        _highestPlatformY = startPlatformY;
        _lastGap = 0;

        GeneratePlatformsAbove(cameraTopY, target);
    }

    public void GeneratePlatformsAbove(double cameraTopY, List<Platform> target)
    {
        double spawnCeilingY = cameraTopY - SpawnMarginAboveCamera;
        if (_highestPlatformY <= spawnCeilingY)
        {
            return;
        }

        double minGap = _maxJumpHeight * MinGapRatio;
        double maxGap = _maxJumpHeight * MaxGapRatio;
        double maxPairGap = _maxJumpHeight * MaxPairJumpRatio;

        while (_highestPlatformY > spawnCeilingY)
        {
            double currentMaxGap = Math.Clamp(maxPairGap - _lastGap, minGap, maxGap);
            double gap = minGap + _random.NextDouble() * (currentMaxGap - minGap);

            double nextY = _highestPlatformY - gap;
            double nextX = _random.NextDouble() * (_screenWidth - Platform.DefaultWidth);

            target.Add(CreateRandomPlatform(nextX, nextY));
            _highestPlatformY = nextY;
            _lastGap = gap;
        }
    }

    private Platform CreateRandomPlatform(double x, double y)
    {
        double roll = _random.NextDouble() * _totalWeight;
        double cumulative = 0;

        for (int i = 0; i < _rules.Count; i++)
        {
            cumulative += _rules[i].Weight;
            if (roll < cumulative)
            {
                return _rules[i].Factory(x, y);
            }
        }

        return new StandardPlatform(x, y);
    }

    private List<PlatformSpawnRule> CreateDefaultRules()
    {
        return
        [
            new PlatformSpawnRule(0.10, (x, y) =>
            {
                double speed = 80.0 + _random.NextDouble() * 90.0;
                int direction = _random.Next(2) == 0 ? -1 : 1;
                return new MovingPlatform(x, y, speed, direction);
            }),
            new PlatformSpawnRule(0.02, (x, y) => new JumpboostPlatform(x, y)),
            new PlatformSpawnRule(0.08, (x, y) => new BreakablePlatform(x, y)),
            new PlatformSpawnRule(0.80, (x, y) => new StandardPlatform(x, y))
        ];
    }
}