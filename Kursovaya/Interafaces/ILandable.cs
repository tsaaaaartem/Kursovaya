namespace Kursovaya;

public interface ILandable
{
    Bounds Hitbox { get; }
    void OnLand(IJumpable jumper);
}