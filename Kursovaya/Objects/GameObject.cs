namespace Kursovaya;

public abstract class GameObject
{
    public double X { get; protected set; }
    public double Y { get; protected set; }
    public double Width { get; protected set; }
    public double Height { get; protected set; }
    public bool IsDestroyed { get; protected set; }

    public virtual Bounds Hitbox => new(X, Y, Width, Height);

    protected GameObject(double x, double y, double width, double height)
    {
        X = x;
        Y = y;
        Width = width;
        Height = height;
    }

    public void Destroy()
    {
        IsDestroyed = true;
    }

    protected void WrapHorizontal(double screenWidth)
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