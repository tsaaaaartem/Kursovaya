using System.Diagnostics;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Kursovaya;

public partial class MainWindow : Window
{
    private static readonly Brush PlayerFillBrush = Brushes.Yellow;

    private Engine? _engine;
    private readonly Dictionary<GameObject, (UIElement Element, TranslateTransform Transform)> _visuals = new();
    private readonly Stopwatch _frameStopwatch = new();

    private TimeSpan _lastRenderingTime = TimeSpan.Zero;
    private bool _isRenderLoopActive;
    private bool _leftPressed;
    private bool _rightPressed;
    private double _totalHeightClimbed;
    
    private const double ScorePixelsPerPoint = 10.0;

    
    public event Action<int>? ScoreUpdated;

    public MainWindow()
    {
        InitializeComponent();
        Loaded += MainWindow_Loaded;
    }

    private static SolidColorBrush CreateFrozenBrush(Color color)
    {
        var brush = new SolidColorBrush(color);
        brush.Freeze();
        return brush;
    }

    private void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        if (_engine != null)
        {
            return;
        }

        _engine = new Engine(GameCanvas.ActualWidth, GameCanvas.ActualHeight);
        _engine.ObjectSpawned += OnObjectSpawned;
        _engine.ObjectRemoved += OnObjectRemoved;
        _engine.FrameUpdated += OnFrameUpdated;
        _engine.ScoreUpdated += OnScoreUpdated;
        _engine.MultiplierUpdated += OnMultiplierUpdated;

        RestartGame();
    }

    protected override void OnClosed(EventArgs e)
    {
        StopRenderLoop();

        if (_engine != null)
        {
            _engine.Stop();
            _engine.ObjectSpawned -= OnObjectSpawned;
            _engine.ObjectRemoved -= OnObjectRemoved;
            _engine.FrameUpdated -= OnFrameUpdated;
            _engine.ScoreUpdated -= OnScoreUpdated;
            _engine.MultiplierUpdated -= OnMultiplierUpdated;
        }

        base.OnClosed(e);
    }

    protected override void OnDeactivated(EventArgs e)
    {
        _leftPressed = false;
        _rightPressed = false;
        _engine?.SetPlayerInput(false, false);
        base.OnDeactivated(e);
    }

    private void RestartGame()
    {
        if (_engine == null)
        {
            return;
        }

        _leftPressed = false;
        _rightPressed = false;

        Focus();
        Keyboard.Focus(this);

        _engine.StartGame();
        StartRenderLoop();
    }

    private void StartRenderLoop()
    {
        _lastRenderingTime = TimeSpan.Zero;
        _frameStopwatch.Restart();

        if (!_isRenderLoopActive)
        {
            CompositionTarget.Rendering += OnRendering;
            _isRenderLoopActive = true;
        }
    }

    private void StopRenderLoop()
    {
        if (_isRenderLoopActive)
        {
            CompositionTarget.Rendering -= OnRendering;
            _isRenderLoopActive = false;
        }

        _frameStopwatch.Stop();
        _lastRenderingTime = TimeSpan.Zero;
    }

    private void OnRendering(object? sender, EventArgs e)
    {
        if (_engine == null || !_engine.IsRunning)
        {
            StopRenderLoop();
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

        double deltaTime = _frameStopwatch.Elapsed.TotalSeconds;
        if (deltaTime <= 0)
        {
            return;
        }

        _frameStopwatch.Restart();
        _engine.Tick(deltaTime);

        if (!_engine.IsRunning)
        {
            StopRenderLoop();
        }
    }

    private void OnObjectSpawned(GameObject gameObject)
    {
        UIElement visual = CreateVisualForObject(gameObject);
        var transform = new TranslateTransform(gameObject.X, gameObject.Y);
        visual.RenderTransform = transform;

        _visuals[gameObject] = (visual, transform);
        GameCanvas.Children.Add(visual);
    }

    private void OnObjectRemoved(GameObject gameObject)
    {
        if (_visuals.Remove(gameObject, out var visual))
        {
            GameCanvas.Children.Remove(visual.Element);
        }
    }

    private void OnFrameUpdated()
    {
        foreach (var (obj, (_, transform)) in _visuals)
        {
            transform.X = obj.X;
            transform.Y = obj.Y;
        }
    }

    private static UIElement CreateVisualForObject(GameObject obj)
    {
        return obj switch
        {
            Player => new Ellipse
            {
                Width = obj.Width,
                Height = obj.Height,
                Fill = PlayerFillBrush,
            },
            StandardPlatform => new Rectangle
            {
                Width = obj.Width,
                Height = obj.Height,
                Fill = Brushes.Gray
            },
            MovingPlatform => new Rectangle
            {
                Width = obj.Width,
                Height = obj.Height,
                Fill = Brushes.Coral
            },
            JumpboostPlatform => new Rectangle
            {
                Width = obj.Width,
                Height = obj.Height,
                Fill = Brushes.DarkMagenta
            },
            BreakablePlatform => new Rectangle()
            {
                Width = obj.Width,
                Height = obj.Height,
                Fill = Brushes.LightSlateGray
            },
            _ => new Rectangle
            {
                Width = obj.Width,
                Height = obj.Height,
                Fill = Brushes.Red
            }
        };
    }
    
    private void OnScoreUpdated(int score)
    {
        ScoreTextBlock.Text = $"Счёт: {score}";
    }

    private void OnMultiplierUpdated(int multiplier)
    {
        MultiplierTextBlock.Text = $"x{multiplier}";
    }
    
    private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (_engine == null)
        {
            return;
        }

        Key key = e.Key == Key.ImeProcessed ? e.ImeProcessedKey : e.Key;

        if (key == Key.Space && !e.IsRepeat)
        {
            RestartGame();
            e.Handled = true;
            return;
        }

        if (!_engine.IsRunning)
        {
            return;
        }

        if (key == Key.Left || key == Key.A)
        {
            _leftPressed = true;
            _engine.SetPlayerInput(_leftPressed, _rightPressed);
            e.Handled = true;
        }
        else if (key == Key.Right || key == Key.D)
        {
            _rightPressed = true;
            _engine.SetPlayerInput(_leftPressed, _rightPressed);
            e.Handled = true;
        }
    }

    private void Window_PreviewKeyUp(object sender, KeyEventArgs e)
    {
        if (_engine == null)
        {
            return;
        }

        Key key = e.Key == Key.ImeProcessed ? e.ImeProcessedKey : e.Key;

        if (key == Key.Left || key == Key.A)
        {
            _leftPressed = false;
            _engine.SetPlayerInput(_leftPressed, _rightPressed);
        }
        else if (key == Key.Right || key == Key.D)
        {
            _rightPressed = false;
            _engine.SetPlayerInput(_leftPressed, _rightPressed);
        }
    }
}