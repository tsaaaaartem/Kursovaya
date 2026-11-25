namespace Kursovaya;

public class Camera
{
    private const double FollowSpeed = 6.5;
    private const double MiddleLineRatio = 0.6;
    private const double UpperClampRatio = 0.22;

    private readonly double _screenHeight;

    public Camera(double screenHeight)
    {
        _screenHeight = screenHeight;
    }

    public double CalculateShiftY(double playerY, double deltaTime)
    {
        double middleLine = _screenHeight * MiddleLineRatio;
        if (playerY >= middleLine)
        {
            return 0;
        }

        double upperClampLine = _screenHeight * UpperClampRatio;
        double desiredShift = middleLine - playerY;
        double smoothShift = desiredShift * Math.Min(1.0, FollowSpeed * deltaTime);

        if (playerY + smoothShift < upperClampLine)
        {
            smoothShift = upperClampLine - playerY;
        }

        return smoothShift > 0 ? smoothShift : 0;
    }
}