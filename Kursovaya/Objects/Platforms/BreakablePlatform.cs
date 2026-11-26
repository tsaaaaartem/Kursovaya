namespace Kursovaya;

public class BreakablePlatform : Platform
{
    public BreakablePlatform(double x, double y, double width = DefaultWidth, double height = DefaultHeight)
        : base(x, y, width, height)
    {
    }

    public override void OnPlayerLand(Player player)
    {
        base.OnPlayerLand(player);
        Destroy();
    }
}