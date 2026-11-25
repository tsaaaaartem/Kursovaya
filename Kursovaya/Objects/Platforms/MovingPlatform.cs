namespace Kursovaya;

public class MovingPlatform : Platform, IMovable, IScreenWrappable
{
    private readonly double _speed;
    private readonly int _direction;

    public MovingPlatform(
        double x,
        double y,
        double speed,
        int direction,
        double width = DefaultWidth,
        double height = DefaultHeight)
        : base(x, y, width, height)
    {
        _speed = speed;
        _direction = direction >= 0 ? 1 : -1;
    }

    public void Move(double deltaTime)
    {
        X += _speed * _direction * deltaTime;
    }

    public void WrapScreen(double screenWidth)
    {
        if (X + Width < 0)
        {
            X = screenWidth;
        }
        else if (X > screenWidth)
        {
            X = -Width;
        }
    }
}