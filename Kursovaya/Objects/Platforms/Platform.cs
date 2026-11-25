namespace Kursovaya;

public class Platform : GameObject
{
    public const double DefaultWidth = 80;
    public const double DefaultHeight = 20;

    public Platform(double x, double y, double width = DefaultWidth, double height = DefaultHeight)
        : base(x, y, width, height)
    {
    }

    public virtual void OnPlayerLand(Player player)
    {
        player.LandOn(Y);
    }

    public virtual void OnCollision(GameObject other)
    {
        if (other is Player player)
        {
            OnPlayerLand(player);
        }
    }

    public override void Update(double deltaTime)
    {

    }
}