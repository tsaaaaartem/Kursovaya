namespace Kursovaya;

public abstract class Platform : GameObject, ILandable
{
    public const double DefaultWidth = 80;
    public const double DefaultHeight = 18;

    protected Platform(double x, double y, double width = DefaultWidth, double height = DefaultHeight)
        : base(x, y, width, height)
    {
    }

    public virtual void OnLand(IJumpable jumper)
    {
        jumper.LandOn(Y);
    }
}