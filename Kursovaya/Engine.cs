using System.Diagnostics;
using System.Windows.Media;

namespace Kursovaya;

public class Engine
{
    private const double CameraFollowSpeed = 6.5;
    private const double MaxDeltaTime = 0.05;

    private readonly Spawner _spawner;
    private readonly Stopwatch _stopwatch = new();
    private readonly List<GameObject> _objects = new();
    private readonly List<Platform> _spawnBuffer = new();

    private Player? _player;
    private bool _isRunning;
    private TimeSpan _lastRenderingTime = TimeSpan.Zero;

    public double ScreenWidth { get; }
    public double ScreenHeight { get; }
    public bool IsRunning => _isRunning;

    public event Action<GameObject>? ObjectSpawned;
    public event Action<GameObject>? ObjectRemoved;
    public event Action? FrameUpdated;

    public Engine(double screenWidth, double screenHeight)
    {
        ScreenWidth = screenWidth;
        ScreenHeight = screenHeight;
        _spawner = new Spawner(screenWidth);
    }

    public void StartGame()
    {
        StopAndClear();

        double startX = (ScreenWidth - Player.DefaultWidth) / 2.0;
        double startY = ScreenHeight - 130.0;

        _player = new Player(startX, startY, ScreenWidth);
        AddObject(_player);

        _spawnBuffer.Clear();
        _spawner.CreateInitialPlatforms(
            startX + Player.DefaultWidth / 2.0,
            startY + Player.DefaultHeight + 18.0,
            _spawnBuffer);

        for (int i = 0; i < _spawnBuffer.Count; i++)
        {
            AddObject(_spawnBuffer[i]);
        }

        _player.Jump();

        _isRunning = true;
        _lastRenderingTime = TimeSpan.Zero;
        _stopwatch.Restart();
        CompositionTarget.Rendering += OnRendering;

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

    private void OnRendering(object? sender, EventArgs e)
    {
        if (!_isRunning || _player == null)
        {
            return;
        }

        if (e is RenderingEventArgs args)
        {
            if (args.RenderingTime == _lastRenderingTime)
            {
                return;
            }

            _lastRenderingTime = args.RenderingTime;
        }

        double deltaTime = _stopwatch.Elapsed.TotalSeconds;
        if (deltaTime <= 0)
        {
            return;
        }

        _stopwatch.Restart();
        deltaTime = Math.Min(deltaTime, MaxDeltaTime);

        for (int i = 0; i < _objects.Count; i++)
        {
            _objects[i].Update(deltaTime);
        }

        ResolveCollisions();
        UpdateCamera(deltaTime);

        _spawnBuffer.Clear();
        _spawner.GeneratePlatformsAbove(_spawnBuffer);
        for (int i = 0; i < _spawnBuffer.Count; i++)
        {
            AddObject(_spawnBuffer[i]);
        }

        RemoveOutdatedObjects();

        if (_player.Y > ScreenHeight)
        {
            FinishGame();
            return;
        }

        FrameUpdated?.Invoke();
    }

    private void ResolveCollisions()
    {
        if (_player == null || _player.VelocityY <= 0)
        {
            return;
        }

        for (int i = 0; i < _objects.Count; i++)
        {
            if (_objects[i] is Platform platform)
            {
                bool horizontalOverlap = _player.X + _player.Width > platform.X &&
                                         _player.X < platform.X + platform.Width;
                bool crossedTopEdge = _player.PreviousBottom <= platform.Y + 10.0 &&
                                      _player.Y + _player.Height >= platform.Y;

                if (horizontalOverlap && crossedTopEdge)
                {
                    platform.OnCollision(_player);
                    break;
                }
            }
        }
    }

    private void UpdateCamera(double deltaTime)
    {
        if (_player == null)
        {
            return;
        }

        double middleLine = ScreenHeight * 0.5;
        double upperClampLine = ScreenHeight * 0.22;

        if (_player.Y >= middleLine)
        {
            return;
        }

        double desiredShift = middleLine - _player.Y;
        double smoothShift = desiredShift * Math.Min(1.0, CameraFollowSpeed * deltaTime);

        if (_player.Y + smoothShift < upperClampLine)
        {
            smoothShift = upperClampLine - _player.Y;
        }

        if (smoothShift <= 0)
        {
            return;
        }

        for (int i = 0; i < _objects.Count; i++)
        {
            _objects[i].ShiftY(smoothShift);
        }

        _spawner.ShiftSpawnTrackers(smoothShift);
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

            if (obj.Y > ScreenHeight + 50.0)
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
        CompositionTarget.Rendering -= OnRendering;
        _stopwatch.Stop();

        FrameUpdated?.Invoke();
    }

    private void StopAndClear()
    {
        _isRunning = false;
        CompositionTarget.Rendering -= OnRendering;
        _stopwatch.Stop();
        _lastRenderingTime = TimeSpan.Zero;

        for (int i = _objects.Count - 1; i >= 0; i--)
        {
            RemoveObjectAt(i);
        }

        _player = null;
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