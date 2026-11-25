using System.Windows;

namespace Kursovaya;

public interface ICollidable
{
    Rect Hitbox { get; }
    void OnCollision(GameObject other);
}