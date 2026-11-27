namespace Kursovaya;

public interface ICollidable
{
    Bounds Hitbox { get; }
    void OnCollision(GameObject other);
}