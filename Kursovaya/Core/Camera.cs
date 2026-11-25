namespace Kursovaya;

public class Camera
{
    private const double FollowSpeed = 6.5;
    private const double MiddleLineRatio = 0.6;
    private const double UpperClampRatio = 0.22;
    private const double SnapThreshold = 0.5;

    private readonly double _screenHeight;
    private double _cachedTargetY;

    public Camera(double screenHeight)
    {
        _screenHeight = screenHeight;
        ResetCameraTargetY();
    }

    public void ResetCameraTargetY()
    {
        _cachedTargetY = _screenHeight * MiddleLineRatio;
    }

    public double CalculateShiftY(double playerY, double deltaTime)
    {
        double middleLine = _screenHeight * MiddleLineRatio;
        
        if (playerY < _cachedTargetY)
        {
            _cachedTargetY = playerY;
        }

        double desiredShift = middleLine - _cachedTargetY;
        if (desiredShift <= 0)
        {
            return 0;
        }
        
        double smoothShift = desiredShift <= SnapThreshold
            ? desiredShift
            : desiredShift * Math.Min(1.0, FollowSpeed * deltaTime);


        double upperClampLine = _screenHeight * UpperClampRatio;
        if (playerY + smoothShift < upperClampLine)
        {
            smoothShift = upperClampLine - playerY;
        }

        smoothShift = Math.Min(smoothShift, desiredShift);

        _cachedTargetY += smoothShift;

        return smoothShift > 0 ? smoothShift : 0;
    }
}