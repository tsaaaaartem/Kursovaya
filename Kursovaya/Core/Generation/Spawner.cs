namespace Kursovaya;

public class Spawner
{
    private const double SpawnMarginAboveCamera = 40.0;
    private const double MaxPairJumpRatio = 0.90;
    private const double SkipMinRatio = 0.72;
    private const double MaxSkipGapRatio = 0.85;
    private const double MinSkipDifficulty = 0.142;

    private readonly double _screenWidth;
    private readonly double _maxJumpHeight;
    private readonly Random _random = new();
    private readonly Dictionary<Type, Func<double, double, double, Platform>> _platformFactories = new();

    private double _highestPlatformY;
    private double _lastGap;
    private bool _lastWasSkipped;

    public Spawner(double screenWidth, double maxJumpHeight)
    {
        _screenWidth = screenWidth;
        _maxJumpHeight = maxJumpHeight;

        RegisterDefaultPlatforms();
    }

    public void RegisterPlatform<T>(Func<double, double, double, Platform> factory) where T : Platform
    {
        _platformFactories[typeof(T)] = factory;
    }

    public void Reset()
    {
        _highestPlatformY = 0;
        _lastGap = 0;
        _lastWasSkipped = false;
    }

    public void CreateInitialPlatforms(
        double playerCenterX,
        double startPlatformY,
        double cameraTopY,
        GenerationPreset preset,
        double difficulty,
        List<Platform> target)
    {
        Reset();

        double startX = Math.Clamp(
            playerCenterX - Platform.DefaultWidth / 2.0,
            0,
            _screenWidth - Platform.DefaultWidth);

        target.Add(new StandardPlatform(startX, startPlatformY));
        _highestPlatformY = startPlatformY;

        GeneratePlatformsAbove(cameraTopY, preset, difficulty, target);
    }

    public void GeneratePlatformsAbove(
        double cameraTopY,
        GenerationPreset preset,
        double difficulty,
        List<Platform> target)
    {
        double spawnCeilingY = cameraTopY - SpawnMarginAboveCamera;
        if (_highestPlatformY <= spawnCeilingY)
        {
            return;
        }

        double gapBonus = preset.ScaleGapWithDifficulty ? difficulty * 0.10 : 0;
        double minGapRatio = Math.Clamp(preset.MinGapRatio + gapBonus, 0.25, 0.43);
        double maxGapRatio = Math.Clamp(preset.MaxGapRatio + gapBonus, minGapRatio, 0.56);

        double skipChance = 0;
        if (difficulty >= MinSkipDifficulty)
        {
            double skipProgress = Math.Clamp(
                (difficulty - MinSkipDifficulty) / (1.0 - MinSkipDifficulty),
                0.0,
                1.0);
            skipChance = Math.Clamp(
                preset.SkipChance + preset.SkipDifficultyBonus * skipProgress,
                0.0,
                0.70);
        }

        while (_highestPlatformY > spawnCeilingY)
        {
            double gap = PickGap(minGapRatio, maxGapRatio, skipChance);
            double nextY = _highestPlatformY - gap;
            double nextX = _random.NextDouble() * (_screenWidth - Platform.DefaultWidth);

            target.Add(CreatePlatform(nextX, nextY, preset, difficulty));
            _highestPlatformY = nextY;
        }
    }

    private double PickGap(double minGapRatio, double maxGapRatio, double skipChance)
    {
        if (!_lastWasSkipped && skipChance > 0 && _random.NextDouble() < skipChance)
        {
            _lastWasSkipped = true;
            double skipRatio = SkipMinRatio + _random.NextDouble() * (MaxSkipGapRatio - SkipMinRatio);
            double skipGap = _maxJumpHeight * skipRatio;
            _lastGap = skipGap;
            return skipGap;
        }

        double minGap = _maxJumpHeight * minGapRatio;
        double maxGap = _maxJumpHeight * maxGapRatio;
        double maxPairGap = _maxJumpHeight * MaxPairJumpRatio;
        
        double allowedMaxGap = _lastWasSkipped
            ? maxGap
            : Math.Min(maxGap, maxPairGap - _lastGap);

        double allowedMinGap = Math.Min(minGap, allowedMaxGap);
        double gap = allowedMinGap + _random.NextDouble() * (allowedMaxGap - allowedMinGap);

        _lastWasSkipped = false;
        _lastGap = gap;
        return gap;
    }

    private Platform CreatePlatform(double x, double y, GenerationPreset preset, double difficulty)
    {
        Type chosenType = PickPlatformType(preset, difficulty);

        if (_platformFactories.TryGetValue(chosenType, out var factory))
        {
            return factory(x, y, difficulty);
        }

        return new StandardPlatform(x, y);
    }

    private Type PickPlatformType(GenerationPreset preset, double difficulty)
    {
        double totalWeight = 0;

        foreach (var pair in preset.PlatformWeights)
        {
            double weight = GetPlatformWeight(pair.Key, pair.Value, preset, difficulty);
            if (weight > 0)
            {
                totalWeight += weight;
            }
        }

        if (totalWeight <= 0)
        {
            return typeof(StandardPlatform);
        }

        double roll = _random.NextDouble() * totalWeight;
        double sum = 0;

        foreach (var pair in preset.PlatformWeights)
        {
            double weight = GetPlatformWeight(pair.Key, pair.Value, preset, difficulty);
            if (weight <= 0)
            {
                continue;
            }

            sum += weight;
            if (roll < sum)
            {
                return pair.Key;
            }
        }

        return typeof(StandardPlatform);
    }

    private static double GetPlatformWeight(
        Type platformType,
        double baseWeight,
        GenerationPreset preset,
        double difficulty)
    {
        double weight = baseWeight;
        if (preset.DifficultyPlatformBonus.TryGetValue(platformType, out double bonus))
        {
            weight += bonus * difficulty;
        }

        return weight;
    }

    private void RegisterDefaultPlatforms()
    {
        RegisterPlatform<StandardPlatform>((x, y, _) => new StandardPlatform(x, y));
        RegisterPlatform<BreakablePlatform>((x, y, _) => new BreakablePlatform(x, y));
        RegisterPlatform<JumpboostPlatform>((x, y, _) => new JumpboostPlatform(x, y));
        RegisterPlatform<MovingPlatform>((x, y, difficulty) =>
        {
            double speed = 80.0 + difficulty * 70.0 + _random.NextDouble() * 90.0;
            int direction = _random.Next(2) == 0 ? -1 : 1;
            return new MovingPlatform(x, y, speed, direction);
        });
    }
}