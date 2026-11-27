using System.Diagnostics;
using System.Windows.Media;

namespace Kursovaya;

public class GameLoop
{
    private readonly Stopwatch _stopwatch = new();
    private TimeSpan _lastRenderingTime = TimeSpan.Zero;
    private bool _isActive;

    public event Action<double>? Tick;

    public void Start()
    {
        _lastRenderingTime = TimeSpan.Zero;
        _stopwatch.Restart();

        if (!_isActive)
        {
            CompositionTarget.Rendering += OnRendering;
            _isActive = true;
        }
    }

    public void Stop()
    {
        if (_isActive)
        {
            CompositionTarget.Rendering -= OnRendering;
            _isActive = false;
        }

        _stopwatch.Stop();
        _lastRenderingTime = TimeSpan.Zero;
    }

    private void OnRendering(object? sender, EventArgs e)
    {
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
        Tick?.Invoke(deltaTime);
    }
}