namespace Kursovaya;

public class CollisionResolver
{
    private const double TopEdgeTolerance = 10.0;

    public event Action<ILandable>? PlayerLanded;

    public void Resolve(Player player, IReadOnlyList<GameObject> objects)
    {
        ResolveLandings(player, objects);
        ResolveGeneralCollisions(player, objects);
    }

    private void ResolveLandings(Player player, IReadOnlyList<GameObject> objects)
    {
        if (player.VelocityY <= 0)
        {
            return;
        }

        Bounds playerBox = player.Hitbox;

        for (int i = 0; i < objects.Count; i++)
        {
            GameObject obj = objects[i];
            if (obj.IsDestroyed || obj is not ILandable landable)
            {
                continue;
            }

            Bounds surfaceBox = landable.Hitbox;
            bool horizontalOverlap = playerBox.Right > surfaceBox.Left &&
                                     playerBox.Left < surfaceBox.Right;
            bool crossedTopEdge = player.PreviousBottom <= surfaceBox.Top + TopEdgeTolerance &&
                                  playerBox.Bottom >= surfaceBox.Top;

            if (horizontalOverlap && crossedTopEdge)
            {
                landable.OnLand(player);
                PlayerLanded?.Invoke(landable);
                break;
            }
        }
    }

    private static void ResolveGeneralCollisions(Player player, IReadOnlyList<GameObject> objects)
    {
        Bounds playerBox = player.Hitbox;

        for (int i = 0; i < objects.Count; i++)
        {
            GameObject obj = objects[i];
            if (obj == player || obj.IsDestroyed || obj is not ICollidable collidable)
            {
                continue;
            }

            if (playerBox.Intersects(collidable.Hitbox))
            {
                collidable.OnCollision(player);
            }
        }
    }
}