namespace Kursovaya;

public class CollisionResolver
{
    private const double TopEdgeTolerance = 10.0;
    
    public event Action<Platform>? PlayerLanded;

    public void Resolve(Player player, IReadOnlyList<GameObject> objects)
    {
        if (player.VelocityY <= 0)
        {
            return;
        }

        for (int i = 0; i < objects.Count; i++)
        {
            if (objects[i] is Platform platform)
            {
                bool horizontalOverlap = player.X + player.Width > platform.X &&
                                         player.X < platform.X + platform.Width;
                bool crossedTopEdge = player.PreviousBottom <= platform.Y + TopEdgeTolerance &&
                                      player.Y + player.Height >= platform.Y;

                if (horizontalOverlap && crossedTopEdge)
                {
                    platform.OnCollision(player);
                    PlayerLanded?.Invoke(platform);
                    break;
                }
            }
        }
    }
}