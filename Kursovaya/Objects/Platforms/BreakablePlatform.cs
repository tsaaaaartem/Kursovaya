namespace Kursovaya;

public class BreakablePlatform : Platform
{
    public event Action<BreakablePlatform>? Broken;

    public BreakablePlatform(double x, double y, double width = DefaultWidth, double height = DefaultHeight)
        : base(x, y, width, height)
    {
    }

    public override void OnLand(IJumpable jumper)
    {
        base.OnLand(jumper);
        Destroy();
        Broken?.Invoke(this);
    }
}