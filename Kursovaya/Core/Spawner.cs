using System;
using System.Collections.Generic;
using Kursovaya;

namespace Kursovaya;

public class Spawner
{
    private const double MinGapRatio = 0.34;
    private const double MaxGapRatio = 0.56;
    private const double MaxPairJumpRatio = 0.90;

    private const double InitialWaveDelay = 3.0;
    private const double MinHorizontalDistanceFromPlayer = 85.0;
    private const double MinDistanceBetweenWaveObjects = 65.0;

    private readonly double _screenWidth;
    private readonly Random _random = new();

    private double _highestPlatformY;
    private double _lastGap;
    private double _waveTimer;

    public Spawner(double screenWidth)
    {
        _screenWidth = screenWidth;
    }

    public void Reset()
    {
        _highestPlatformY = 0;
        _lastGap = 0;
        _waveTimer = InitialWaveDelay;
    }

    public void ShiftSpawnTrackers(double deltaY)
    {
        _highestPlatformY += deltaY;
    }

    public void CreateInitialPlatforms(double playerCenterX, double startPlatformY, List<Platform> target)
    {
        Reset();

        double startX = Math.Clamp(
            playerCenterX - Platform.DefaultWidth / 2.0,
            0,
            _screenWidth - Platform.DefaultWidth);

        target.Add(new StandardPlatform(startX, startPlatformY));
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

            target.Add(CreateRandomPlatform(nextX, nextY));
            _highestPlatformY = nextY;
            _lastGap = gap;
        }
    }

    private Platform CreateRandomPlatform(double x, double y)
    {
        double roll = _random.NextDouble();

        if (roll < 0.1)
        {
            double speed = 80.0 + _random.NextDouble() * 90.0;
            int direction = _random.Next(2) == 0 ? -1 : 1;
            return new MovingPlatform(x, y, speed, direction);
        }

        if (roll < 0.12)
        {
            return new JumpboostPlatform(x, y);
        }

        if (roll < 0.2)
        {
            return new BreakablePlatform(x, y);
        }
        
        return new StandardPlatform(x, y);
    }

    private double PickSpawnX(double objectWidth, double playerCenterX, List<double> usedCentersX)
    {
        double maxX = Math.Max(0, _screenWidth - objectWidth);
        double fallbackX = _random.NextDouble() * maxX;

        for (int attempt = 0; attempt < 20; attempt++)
        {
            double candidateX = _random.NextDouble() * maxX;
            double candidateCenterX = candidateX + objectWidth / 2.0;

            if (Math.Abs(candidateCenterX - playerCenterX) < MinHorizontalDistanceFromPlayer)
            {
                continue;
            }

            bool tooCloseToOther = false;
            for (int i = 0; i < usedCentersX.Count; i++)
            {
                if (Math.Abs(candidateCenterX - usedCentersX[i]) < MinDistanceBetweenWaveObjects)
                {
                    tooCloseToOther = true;
                    break;
                }
            }

            if (!tooCloseToOther)
            {
                return candidateX;
            }
        }

        return fallbackX;
    }
}