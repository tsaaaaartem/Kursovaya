namespace Kursovaya;

public class Camera
{
    private const double FollowSpeed = 6.5;
    private const double MiddleLineRatio = 0.6;
    private const double UpperClampRatio = 0.22;
    private const double SnapThreshold = 0.5;

    private readonly double _screenHeight;
    private double _targetY;

    public double Y { get; private set; }
    public double BottomY => Y + _screenHeight;
    public double FollowLineY => _screenHeight * MiddleLineRatio;

    public Camera(double screenHeight)
    {
        _screenHeight = screenHeight;
    }

    public void Reset()
    {
        Y = 0;
        _targetY = 0;
    }

    public double Update(double playerY, double deltaTime)
    {
        double prevY = Y;

        double desiredCameraY = playerY - _screenHeight * MiddleLineRatio;
        if (desiredCameraY < _targetY)
        {
            _targetY = desiredCameraY;
        }

        double distance = Y - _targetY;
        if (distance > 0)
        {
            double step = distance <= SnapThreshold
                ? distance
                : distance * Math.Min(1.0, FollowSpeed * deltaTime);

            Y -= step;
        }

        double maxCameraY = playerY - _screenHeight * UpperClampRatio;
        if (Y > maxCameraY)
        {
            Y = maxCameraY;
        }

        return prevY - Y;
    }
}