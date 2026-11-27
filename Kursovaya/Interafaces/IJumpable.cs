namespace Kursovaya;

public interface IJumpable
{
    void LandOn(double surfaceY, double boostMultiplier = 1.0);
}