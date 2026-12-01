namespace Kursovaya;

public class CollisionResolver
{
    private const double TopEdgeTolerance = 10.0;

    public event Action<ILandable>? PlayerLanded;

    public void Resolve(Player player, IReadOnlyList<GameObject> objects, Bounds visibleArea)
    {
        ResolveLandings(player, objects, visibleArea);
        ResolveGeneralCollisions(player, objects);
    }

    private void ResolveLandings(Player player, IReadOnlyList<GameObject> objects, Bounds visibleArea)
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
            if (surfaceBox.Top >= visibleArea.Bottom || surfaceBox.Bottom <= visibleArea.Top)
            {
                continue;
            }

            double visibleOverlapLeft = Math.Max(visibleArea.Left, Math.Max(playerBox.Left, surfaceBox.Left));
            double visibleOverlapRight = Math.Min(visibleArea.Right, Math.Min(playerBox.Right, surfaceBox.Right));
            bool horizontalOverlap = visibleOverlapRight > visibleOverlapLeft;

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