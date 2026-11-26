namespace Kursovaya;

public class Engine
{
    private const double MaxDeltaTime = 0.05;

    private readonly Spawner _spawner;
    private readonly Camera _camera;
    private readonly Scorer _scorer;
    
    private readonly CollisionResolver _collisionResolver = new();
    
    private readonly List<Platform> _platformBuffer = new();
    private readonly List<GameObject> _objects = new();
    private readonly List<Platform> _spawnBuffer = new();
    
    private Player? _player;
    private bool _isRunning;

    public double ScreenWidth { get; }
    public double ScreenHeight { get; }
    public bool IsRunning => _isRunning;
    public int Score => _scorer.CurrentScore;
    public int ScoreMultiplier => _scorer.Multiplier;
    

    public event Action<GameObject>? ObjectSpawned;
    public event Action<GameObject>? ObjectRemoved;
    public event Action? FrameUpdated;
    public event Action<int>? ScoreUpdated;
    public event Action<int>? MultiplierUpdated;

    public Engine(double screenWidth, double screenHeight)
    {
        ScreenWidth = screenWidth;
        ScreenHeight = screenHeight;
        _spawner = new Spawner(screenWidth);
        _camera = new Camera(screenHeight);
        _collisionResolver = new CollisionResolver();
        _scorer = new Scorer(Player.MaxJumpHeight);
        
        _scorer.ScoreChanged += score => ScoreUpdated?.Invoke(score);
        _scorer.MultiplierChanged += multiplier => MultiplierUpdated?.Invoke(multiplier);
        _collisionResolver.PlayerLanded += _scorer.RegisterLanding;
    }

    public void StartGame()
    {
        StopAndClear();

        double startX = (ScreenWidth - Player.DefaultWidth) / 2.0;
        double startY = ScreenHeight - 130.0;
        double startPlatformY = startY + Player.DefaultHeight + 18.0;

        _scorer.Reset(startPlatformY);

        _player = new Player(startX, startY, ScreenWidth);
        AddObject(_player);

        _spawnBuffer.Clear();
        _spawner.CreateInitialPlatforms(
            startX + Player.DefaultWidth / 2.0,
            startPlatformY,
            _spawnBuffer);

        for (int i = 0; i < _spawnBuffer.Count; i++)
        {
            AddObject(_spawnBuffer[i]);
        }

        _player.Jump();
        _isRunning = true;

        FrameUpdated?.Invoke();
    }

    public void Stop()
    {
        StopAndClear();
    }

    public void SetPlayerInput(bool moveLeft, bool moveRight)
    {
        _player?.SetMoveInput(moveLeft, moveRight);
    }

    public void Tick(double deltaTime)
    {
        if (!_isRunning || _player == null || deltaTime <= 0)
        {
            return;
        }

        deltaTime = Math.Min(deltaTime, MaxDeltaTime);

        for (int i = 0; i < _objects.Count; i++)
        {
            GameObject obj = _objects[i];

            if (obj is IMovable movable)
            {
                movable.Move(deltaTime);
            }

            if (obj is IScreenWrappable wrappable)
            {
                wrappable.WrapScreen(ScreenWidth);
            }
        }

        _collisionResolver.Resolve(_player, _objects);
        RemoveOutdatedObjects();

        if (_player.IsDead)
        {
            FrameUpdated?.Invoke();
            FinishGame();
            return;
        }

        ApplyCameraShift(deltaTime);

        _platformBuffer.Clear();
        _spawner.GeneratePlatformsAbove(_platformBuffer);
        for (int i = 0; i < _platformBuffer.Count; i++)
        {
            AddObject(_platformBuffer[i]);
        }

        RemoveOutdatedObjects();

        if (_player.Y > ScreenHeight)
        {
            FinishGame();
            return;
        }

        FrameUpdated?.Invoke();
    }

    private void ApplyCameraShift(double deltaTime)
    {
        if (_player == null)
        {
            return;
        }

        double shiftY = _camera.CalculateShiftY(_player.Y, deltaTime);
        if (shiftY <= 0)
        {
            return;
        }

        for (int i = 0; i < _objects.Count; i++)
        {
            _objects[i].ShiftY(shiftY);
        }

        _spawner.ShiftSpawnTrackers(shiftY);

        _scorer.AddHeight(shiftY);
    }

    private void RemoveOutdatedObjects()
    {
        for (int i = _objects.Count - 1; i >= 0; i--)
        {
            GameObject obj = _objects[i];
            if (obj == _player)
            {
                continue;
            }

            if (obj.DestroyBool || obj.Y > ScreenHeight + 50.0)
            {
                RemoveObjectAt(i);
            }
        }
    }

    private void FinishGame()
    {
        if (!_isRunning)
        {
            return;
        }

        _isRunning = false;
        FrameUpdated?.Invoke();
    }

    private void StopAndClear()
    {
        _isRunning = false;

        for (int i = _objects.Count - 1; i >= 0; i--)
        {
            RemoveObjectAt(i);
        }

        _player = null;
        _camera.ResetCameraTargetY();
    }

    private void AddObject(GameObject obj)
    {
        _objects.Add(obj);
        ObjectSpawned?.Invoke(obj);
    }

    private void RemoveObjectAt(int index)
    {
        GameObject obj = _objects[index];
        _objects.RemoveAt(index);
        ObjectRemoved?.Invoke(obj);
    }
}