using System.Windows;

namespace Kursovaya;

public class Player : GameObject, IMovable, ICollidable, IScreenWrappable
{
    public const double DefaultWidth = 36;
    public const double DefaultHeight = 36;
    public const double Gravity = 1650.0;
    public const double BaseJumpVelocity = -850.0;

    private const double MaxHorizontalSpeed = 600.0;
    private const double MinHorizontalSpeed = 150.0;
    private const double HorizontalAcceleration = 2000.0;
    private const double HorizontalFriction = 1000.0;

    private readonly double _screenWidth;
    private bool _moveLeft;
    private bool _moveRight;
    public bool IsDead { get; private set; }

    public double VelocityX { get; private set; }
    public double VelocityY { get; private set; }
    public double PreviousBottom { get; private set; }
    
    public Rect Hitbox => new(X, Y, Width, Height);

    public static double MaxJumpHeight =>
        (BaseJumpVelocity * BaseJumpVelocity) / (2.0 * Gravity);

    public Player(double x, double y, double screenWidth)
        : base(x, y, DefaultWidth, DefaultHeight)
    {
        _screenWidth = screenWidth;
        PreviousBottom = y + Height;
    }

    public void SetMoveInput(bool moveLeft, bool moveRight)
    {
        _moveLeft = moveLeft;
        _moveRight = moveRight;
    }

    public void MoveHorizontal(double deltaTime)
    {
        int direction = 0;
        if (_moveLeft) direction -= 1;
        if (_moveRight) direction += 1;

        if (direction != 0)
        {
            if (VelocityX * direction < MinHorizontalSpeed)
            {
                VelocityX = MinHorizontalSpeed * direction;
            }

            VelocityX += direction * HorizontalAcceleration * deltaTime;
            VelocityX = Math.Clamp(VelocityX, -MaxHorizontalSpeed, MaxHorizontalSpeed);
        }
        else
        {
            double deceleration = HorizontalFriction * deltaTime;
            if (Math.Abs(VelocityX) <= deceleration)
            {
                VelocityX = 0;
            }
            else
            {
                VelocityX -= Math.Sign(VelocityX) * deceleration;
            }
        }

        X += VelocityX * deltaTime;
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

    public void LandOn(double platformTopY, double boostmultiplier = 1.0)
    {
        Y = platformTopY - Height;
        PreviousBottom = platformTopY;
        Jump(boostmultiplier);
    }
    
    public void Jump(double boostmultiplier = 1.0)
    {
        VelocityY = BaseJumpVelocity * boostmultiplier;
    }
    

    public void ApplyGravity(double deltaTime)
    {
        double prevVelocityY = VelocityY;
        VelocityY += Gravity * deltaTime;
        Y += (prevVelocityY + VelocityY) * 0.5 * deltaTime;
    }

    public void Move(double deltaTime)
    {
        PreviousBottom = Y + Height;
        MoveHorizontal(deltaTime);
        ApplyGravity(deltaTime);
    }

    public override void ShiftY(double deltaY)
    {
        base.ShiftY(deltaY);
        PreviousBottom += deltaY;
    }
    
    public void OnCollision(GameObject other)
    {
        //
    }
}