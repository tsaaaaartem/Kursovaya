namespace Kursovaya;

public abstract class GameObject
{
    public double X { get; protected set; }
    public double Y { get; protected set; }
    public double Width { get; protected set; }
    public double Height { get; protected set; }
    public bool DestroyBool {get; protected set;}

    protected GameObject(double x, double y, double width, double height)
    {
        X = x;
        Y = y;
        Width = width;
        Height = height;
    }

    public virtual void ShiftY(double deltaY)
    {
        Y += deltaY;
    }
    
    public void Destroy()
    {
        DestroyBool = true;
    }
}