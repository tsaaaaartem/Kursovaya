namespace Kursovaya;

public class Engine
{
    private const double MaxDeltaTime = 0.05;
    private const double DespawnMargin = 50.0;

    private readonly Spawner _spawner;
    private readonly Camera _camera;
    private readonly Scorer _scorer;
    private readonly CollisionResolver _collisionResolver = new();
    private readonly StageManager _stageManager = new();

    private readonly List<GameObject> _objects = new();
    private readonly List<Platform> _spawnBuffer = new();

    private Player? _player;
    private bool _isRunning;

    public double ScreenWidth { get; }
    public double ScreenHeight { get; }
    public double CameraY => _camera.Y;
    public bool IsRunning => _isRunning;
    public int Score => _scorer.CurrentScore;
    public int ScoreMultiplier => _scorer.Multiplier;

    public event Action<GameObject>? ObjectSpawned;
    public event Action<GameObject>? ObjectRemoved;
    public event Action? FrameUpdated;
    public event Action<int>? ScoreUpdated;
    public event Action<int>? MultiplierUpdated;
    public event Action<double>? PlayerJumped;
    public event Action<BreakablePlatform>? PlatformBroken;
    public event Action? GameStarted;
    public event Action<int>? GameOver;
    public event Action<string>? StageChanged;

    public Engine(double screenWidth, double screenHeight)
    {
        ScreenWidth = screenWidth;
        ScreenHeight = screenHeight;
        _spawner = new Spawner(screenWidth, Player.MaxJumpHeight);
        _camera = new Camera(screenHeight);
        _scorer = new Scorer(Player.MaxJumpHeight);

        _scorer.ScoreChanged += score => ScoreUpdated?.Invoke(score);
        _scorer.MultiplierChanged += multiplier => MultiplierUpdated?.Invoke(multiplier);
        _collisionResolver.PlayerLanded += _scorer.RegisterLanding;
        _stageManager.StageChanged += preset => StageChanged?.Invoke(preset.Name);
    }

    public void StartGame()
    {
        StopAndClear();

        double startX = (ScreenWidth - Player.DefaultWidth) / 2.0;
        double startY = ScreenHeight - 130.0;
        double startPlatformY = startY + Player.DefaultHeight + 18.0;

        _scorer.Reset(startPlatformY);
        _stageManager.Reset();

        _player = new Player(startX, startY);
        _player.Jumped += OnPlayerJumped;
        _player.Died += OnPlayerDied;
        AddObject(_player);

        _spawnBuffer.Clear();
        _spawner.CreateInitialPlatforms(
            startX + Player.DefaultWidth / 2.0,
            startPlatformY,
            _camera.Y,
            _stageManager.CurrentPreset,
            _stageManager.Difficulty,
            _spawnBuffer);

        for (int i = 0; i < _spawnBuffer.Count; i++)
        {
            AddObject(_spawnBuffer[i]);
        }

        _isRunning = true;
        _player.Jump();

        FrameUpdated?.Invoke();
        GameStarted?.Invoke();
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

        UpdateMovables(deltaTime);

        _collisionResolver.Resolve(_player, _objects);
        RemoveOutdatedObjects();

        if (!_isRunning)
        {
            return;
        }

        UpdateCameraAndScore(deltaTime);
        _stageManager.Update(_scorer.TotalHeight, deltaTime);
        SpawnPlatformsAboveCamera();
        RemoveOutdatedObjects();

        if (IsPlayerFallenOut())
        {
            _player.Die();
            return;
        }

        FrameUpdated?.Invoke();
    }

    private void UpdateMovables(double deltaTime)
    {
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
    }

    private void UpdateCameraAndScore(double deltaTime)
    {
        if (_player == null)
        {
            return;
        }

        double climbed = _camera.Update(_player.Y, deltaTime);
        _scorer.AddHeight(climbed);
    }

    private void SpawnPlatformsAboveCamera()
    {
        _spawnBuffer.Clear();
        _spawner.GeneratePlatformsAbove(
            _camera.Y,
            _stageManager.CurrentPreset,
            _stageManager.Difficulty,
            _spawnBuffer);

        for (int i = 0; i < _spawnBuffer.Count; i++)
        {
            AddObject(_spawnBuffer[i]);
        }
    }

    private void RemoveOutdatedObjects()
    {
        double despawnY = _camera.BottomY + DespawnMargin;

        for (int i = _objects.Count - 1; i >= 0; i--)
        {
            GameObject obj = _objects[i];
            if (obj == _player)
            {
                continue;
            }

            if (obj.IsDestroyed || obj.Y > despawnY)
            {
                RemoveObjectAt(i);
            }
        }
    }

    private bool IsPlayerFallenOut()
    {
        return _player != null && _player.Y > _camera.BottomY;
    }

    private void OnPlayerJumped(double boostMultiplier)
    {
        PlayerJumped?.Invoke(boostMultiplier);
    }

    private void OnPlayerDied()
    {
        FinishGame();
    }

    private void OnPlatformBroken(BreakablePlatform platform)
    {
        PlatformBroken?.Invoke(platform);
    }

    private void FinishGame()
    {
        if (!_isRunning)
        {
            return;
        }

        _isRunning = false;
        FrameUpdated?.Invoke();
        GameOver?.Invoke(Score);
    }

    private void StopAndClear()
    {
        _isRunning = false;

        if (_player != null)
        {
            _player.Jumped -= OnPlayerJumped;
            _player.Died -= OnPlayerDied;
            _player = null;
        }

        for (int i = _objects.Count - 1; i >= 0; i--)
        {
            RemoveObjectAt(i);
        }

        _camera.Reset();
    }

    private void AddObject(GameObject obj)
    {
        if (obj is BreakablePlatform breakable)
        {
            breakable.Broken += OnPlatformBroken;
        }

        _objects.Add(obj);
        ObjectSpawned?.Invoke(obj);
    }

    private void RemoveObjectAt(int index)
    {
        GameObject obj = _objects[index];
        if (obj is BreakablePlatform breakable)
        {
            breakable.Broken -= OnPlatformBroken;
        }

        _objects.RemoveAt(index);
        ObjectRemoved?.Invoke(obj);
    }
}