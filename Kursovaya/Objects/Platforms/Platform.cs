using System.Windows;

namespace Kursovaya;

public abstract class Platform : GameObject, ICollidable
{
    public const double DefaultWidth = 80;
    public const double DefaultHeight = 18;

    public Rect Hitbox => new(X, Y, Width, Height);

    protected Platform(double x, double y, double width = DefaultWidth, double height = DefaultHeight)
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
}