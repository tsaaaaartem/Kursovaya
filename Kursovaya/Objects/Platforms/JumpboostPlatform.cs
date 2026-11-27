namespace Kursovaya;

public class JumpboostPlatform : Platform
{
    private const double BoostMultiplier = 2.5;

    public JumpboostPlatform(double x, double y, double width = DefaultWidth, double height = DefaultHeight)
        : base(x, y, width, height)
    {
    }

    public override void OnLand(IJumpable jumper)
    {
        jumper.LandOn(Y, BoostMultiplier);
    }
}