namespace Kursovaya;

public class StageManager
{
    private const double HalfDifficultyHeight = 12000.0;

    private readonly List<GenerationPreset> _presets;
    private readonly Dictionary<GenerationPreset, double> _currentWeights = new();
    private readonly Random _random = new();

    private double _stageStartHeight;
    private double _stageTime;

    public GenerationPreset CurrentPreset { get; private set; }
    public double Difficulty { get; private set; }

    public event Action<GenerationPreset>? StageChanged;

    public StageManager()
    {
        _presets = CreatePresets();
        CurrentPreset = _presets[0];
        ResetWeights();
    }

    public void Reset()
    {
        Difficulty = 0;
        ResetWeights();
        SwitchTo(_presets[0], 0);
    }

    public void Update(double totalHeight, double deltaTime)
    {
        Difficulty = totalHeight <= 0
            ? 0
            : totalHeight / (totalHeight + HalfDifficultyHeight);

        _stageTime += deltaTime;
        double climbedInStage = totalHeight - _stageStartHeight;

        bool heightReached = CurrentPreset.MaxHeight > 0 && climbedInStage >= CurrentPreset.MaxHeight;
        bool timeReached = CurrentPreset.MaxDuration > 0 && _stageTime >= CurrentPreset.MaxDuration;

        if (heightReached || timeReached)
        {
            GenerationPreset next = PickNextPreset();
            SwitchTo(next, totalHeight);
        }
    }

    private void ResetWeights()
    {
        _currentWeights.Clear();
        for (int i = 0; i < _presets.Count; i++)
        {
            _currentWeights[_presets[i]] = _presets[i].BaseWeight;
        }
    }

    private GenerationPreset PickNextPreset()
    {
        _currentWeights[CurrentPreset] = CurrentPreset.WeightAfterComplete;

        var available = new List<GenerationPreset>();
        double totalWeight = 0;

        for (int i = 0; i < _presets.Count; i++)
        {
            GenerationPreset preset = _presets[i];
            if (Difficulty < preset.MinDifficulty)
            {
                continue;
            }
            
            if (preset != CurrentPreset)
            {
                _currentWeights[preset] += preset.WeightGain;
            }

            double effectiveWeight = GetEffectiveWeight(preset);
            if (effectiveWeight <= 0)
            {
                continue;
            }

            available.Add(preset);
            totalWeight += effectiveWeight;
        }

        if (available.Count == 0 || totalWeight <= 0)
        {
            return _presets[0];
        }

        double roll = _random.NextDouble() * totalWeight;
        double sum = 0;

        for (int i = 0; i < available.Count; i++)
        {
            sum += GetEffectiveWeight(available[i]);
            if (roll < sum)
            {
                return available[i];
            }
        }

        return available[available.Count - 1];
    }

    private double GetEffectiveWeight(GenerationPreset preset)
    {
        double baseWeight = _currentWeights[preset];
        double difficultyFactor = Math.Max(0.1, 1.0 + Difficulty * preset.DifficultyWeightMultiplier);
        return baseWeight * difficultyFactor;
    }

    private void SwitchTo(GenerationPreset next, double currentHeight)
    {
        CurrentPreset = next;
        _stageStartHeight = currentHeight;
        _stageTime = 0;
        StageChanged?.Invoke(next);
    }

    private static List<GenerationPreset> CreatePresets()
    {
        return new List<GenerationPreset>
        {
            new GenerationPreset
            {
                Name = "Обычный",
                MinDifficulty = 0.0,
                BaseWeight = 2.0,
                WeightGain = 0.4,
                WeightAfterComplete = 0.15,
                DifficultyWeightMultiplier = -0.6,
                MaxHeight = 2000,
                MaxDuration = 25,
                ScaleGapWithDifficulty = true,
                SkipChance = 0.0,
                SkipDifficultyBonus = 0.20,
                PlatformWeights = new Dictionary<Type, double>
                {
                    [typeof(StandardPlatform)] = 0.80,
                    [typeof(MovingPlatform)] = 0.10,
                    [typeof(BreakablePlatform)] = 0.08,
                    [typeof(JumpboostPlatform)] = 0.02
                },
                DifficultyPlatformBonus = new Dictionary<Type, double>
                {
                    [typeof(MovingPlatform)] = 0.25,
                    [typeof(BreakablePlatform)] = 0.20,
                    [typeof(JumpboostPlatform)] = 0.03
                }
            },
            
            new GenerationPreset
            {
                Name = "Пружинная поляна",
                MinDifficulty = 0.08,
                BaseWeight = 1.1,
                WeightGain = 0.4,
                WeightAfterComplete = 0.05,
                DifficultyWeightMultiplier = 0.4,
                MaxHeight = 2200,
                MaxDuration = 12,
                MinGapRatio = 0.36,
                MaxGapRatio = 0.52,
                PlatformWeights = new Dictionary<Type, double>
                {
                    [typeof(StandardPlatform)] = 0.65,
                    [typeof(JumpboostPlatform)] = 0.25,
                    [typeof(BreakablePlatform)] = 0.10
                }
            },
            
            new GenerationPreset
            {
                Name = "Через одну",
                MinDifficulty = 0.142,
                BaseWeight = 1.3,
                WeightGain = 0.5,
                WeightAfterComplete = 0.05,
                DifficultyWeightMultiplier = 1.1,
                MaxHeight = 1600,
                SkipChance = 0.25,
                SkipDifficultyBonus = 0.35,
                PlatformWeights = new Dictionary<Type, double>
                {
                    [typeof(StandardPlatform)] = 0.74,
                    [typeof(MovingPlatform)] = 0.12,
                    [typeof(BreakablePlatform)] = 0.10,
                    [typeof(JumpboostPlatform)] = 0.04
                }
            },

            new GenerationPreset
            {
                Name = "Тонкий лёд",
                MinDifficulty = 0.17,
                BaseWeight = 1.0,
                WeightGain = 0.45,
                WeightAfterComplete = 0.05,
                DifficultyWeightMultiplier = 1.1,
                MaxHeight = 1600,
                MaxDuration = 16,
                SkipChance = 0.10,
                SkipDifficultyBonus = 0.20,
                PlatformWeights = new Dictionary<Type, double>
                {
                    [typeof(StandardPlatform)] = 0.40,
                    [typeof(BreakablePlatform)] = 0.55,
                    [typeof(JumpboostPlatform)] = 0.05
                }
            },

            new GenerationPreset
            {
                Name = "Лёгкий дрейф",
                MinDifficulty = 0.20,
                BaseWeight = 1.0,
                WeightGain = 0.45,
                WeightAfterComplete = 0.05,
                DifficultyWeightMultiplier = 1.2,
                MaxHeight = 1800,
                MaxDuration = 18,
                PlatformWeights = new Dictionary<Type, double>
                {
                    [typeof(StandardPlatform)] = 0.55,
                    [typeof(MovingPlatform)] = 0.38,
                    [typeof(JumpboostPlatform)] = 0.07
                }
            },

            new GenerationPreset
            {
                Name = "Разреженный воздух",
                MinDifficulty = 0.24,
                BaseWeight = 0.9,
                WeightGain = 0.5,
                WeightAfterComplete = 0.05,
                DifficultyWeightMultiplier = 1.5,
                MaxHeight = 1700,
                MinGapRatio = 0.40,
                MaxGapRatio = 0.56,
                SkipChance = 0.45,
                SkipDifficultyBonus = 0.20,
                PlatformWeights = new Dictionary<Type, double>
                {
                    [typeof(StandardPlatform)] = 0.70,
                    [typeof(MovingPlatform)] = 0.15,
                    [typeof(BreakablePlatform)] = 0.10,
                    [typeof(JumpboostPlatform)] = 0.05
                }
            },

            new GenerationPreset
            {
                Name = "Пружинный рывок",
                MinDifficulty = 0.28,
                BaseWeight = 0.8,
                WeightGain = 0.4,
                WeightAfterComplete = 0.05,
                DifficultyWeightMultiplier = 1.1,
                MaxHeight = 3200,
                MaxDuration = 12,
                MinGapRatio = 0.38,
                MaxGapRatio = 0.52,
                SkipChance = 0.20,
                SkipDifficultyBonus = 0.15,
                PlatformWeights = new Dictionary<Type, double>
                {
                    [typeof(StandardPlatform)] = 0.20,
                    [typeof(BreakablePlatform)] = 0.45,
                    [typeof(JumpboostPlatform)] = 0.35
                }
            },

            new GenerationPreset
            {
                Name = "Только хрупкие",
                MinDifficulty = 0.33,
                BaseWeight = 0.75,
                WeightGain = 0.45,
                WeightAfterComplete = 0.04,
                DifficultyWeightMultiplier = 1.8,
                MaxHeight = 1600,
                MaxDuration = 14,
                SkipChance = 0.25,
                SkipDifficultyBonus = 0.20,
                PlatformWeights = new Dictionary<Type, double>
                {
                    [typeof(BreakablePlatform)] = 1.0
                }
            },

            new GenerationPreset
            {
                Name = "Нестабильный подъём",
                MinDifficulty = 0.39,
                BaseWeight = 0.7,
                WeightGain = 0.45,
                WeightAfterComplete = 0.04,
                DifficultyWeightMultiplier = 2.0,
                MaxHeight = 1800,
                MaxDuration = 15,
                SkipChance = 0.15,
                SkipDifficultyBonus = 0.20,
                PlatformWeights = new Dictionary<Type, double>
                {
                    [typeof(MovingPlatform)] = 0.45,
                    [typeof(BreakablePlatform)] = 0.50,
                    [typeof(JumpboostPlatform)] = 0.05
                }
            },

            new GenerationPreset
            {
                Name = "Скоростной хаос",
                MinDifficulty = 0.46,
                BaseWeight = 0.65,
                WeightGain = 0.4,
                WeightAfterComplete = 0.04,
                DifficultyWeightMultiplier = 2.2,
                MaxDuration = 15,
                MinGapRatio = 0.38,
                MaxGapRatio = 0.54,
                SkipChance = 0.30,
                SkipDifficultyBonus = 0.20,
                PlatformWeights = new Dictionary<Type, double>
                {
                    [typeof(StandardPlatform)] = 0.10,
                    [typeof(MovingPlatform)] = 0.35,
                    [typeof(BreakablePlatform)] = 0.40,
                    [typeof(JumpboostPlatform)] = 0.15
                }
            },
            
            new GenerationPreset
            {
                Name = "Только движущиеся",
                MinDifficulty = 0.55,
                BaseWeight = 0.15,
                WeightGain = 0.06,
                WeightAfterComplete = 0.01,
                DifficultyWeightMultiplier = 0.2,
                MaxHeight = 2000,
                MaxDuration = 18,
                SkipChance = 0.15,
                PlatformWeights = new Dictionary<Type, double>
                {
                    [typeof(MovingPlatform)] = 1.0
                }
            }
        };
    }
}