namespace Kursovaya;

public class Player : GameObject, IMovable, IScreenWrappable, IJumpable
{
    public const double DefaultWidth = 36;
    public const double DefaultHeight = 36;
    public const double Gravity = 1650.0;
    public const double BaseJumpVelocity = -850.0;

    private const double MaxHorizontalSpeed = 1000.0;
    private const double MinHorizontalSpeed = 150.0;
    private const double HorizontalAcceleration = 1500.0;
    private const double HorizontalFriction = 1500.0;

    private bool _moveLeft;
    private bool _moveRight;

    public bool IsDead { get; private set; }
    public double VelocityX { get; private set; }
    public double VelocityY { get; private set; }
    public double PreviousBottom { get; private set; }

    public static double MaxJumpHeight =>
        (BaseJumpVelocity * BaseJumpVelocity) / (2.0 * Gravity);

    public event Action<double>? Jumped;
    public event Action? Died;

    public Player(double x, double y)
        : base(x, y, DefaultWidth, DefaultHeight)
    {
        PreviousBottom = y + Height;
    }

    public void SetMoveInput(bool moveLeft, bool moveRight)
    {
        _moveLeft = moveLeft;
        _moveRight = moveRight;
    }

    public void Move(double deltaTime)
    {
        PreviousBottom = Y + Height;
        MoveHorizontal(deltaTime);
        ApplyGravity(deltaTime);
    }

    public void WrapScreen(double screenWidth)
    {
        WrapHorizontal(screenWidth);
    }

    public void LandOn(double surfaceY, double boostMultiplier = 1.0)
    {
        Y = surfaceY - Height;
        PreviousBottom = surfaceY;
        Jump(boostMultiplier);
    }

    public void Jump(double boostMultiplier = 1.0)
    {
        VelocityY = BaseJumpVelocity * boostMultiplier;
        Jumped?.Invoke(boostMultiplier);
    }

    public void Die()
    {
        if (IsDead)
        {
            return;
        }

        IsDead = true;
        Died?.Invoke();
    }

    private void MoveHorizontal(double deltaTime)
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

    private void ApplyGravity(double deltaTime)
    {
        double prevVelocityY = VelocityY;
        VelocityY += Gravity * deltaTime;
        Y += (prevVelocityY + VelocityY) * 0.5 * deltaTime;
    }
}