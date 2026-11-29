namespace Kursovaya;

public class GenerationPreset
{
    public string Name { get; set; } = "";
    
    public double MinDifficulty { get; set; }
    
    public double BaseWeight { get; set; } = 1.0;
    public double WeightGain { get; set; } = 0.5;
    public double WeightAfterComplete { get; set; } = 0.05;
    public double DifficultyWeightMultiplier { get; set; } = 1.0;
    
    public double MaxHeight { get; set; }
    public double MaxDuration { get; set; }
    
    public double MinGapRatio { get; set; } = 0.34;
    public double MaxGapRatio { get; set; } = 0.54;
    public double SkipChance { get; set; }
    public double SkipDifficultyBonus { get; set; }
    public bool ScaleGapWithDifficulty { get; set; }
    
    public Dictionary<Type, double> PlatformWeights { get; set; } = new();
    
    public Dictionary<Type, double> DifficultyPlatformBonus { get; set; } = new();
}