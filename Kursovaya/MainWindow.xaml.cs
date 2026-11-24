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

    private bool _leftPressed;
    private bool _rightPressed;

    public MainWindow()
    {
        InitializeComponent();
        this.Loaded += Window_Loaded;
    }

    private static SolidColorBrush CreateFrozenBrush(Color color)
    {
        var brush = new SolidColorBrush(color);
        brush.Freeze();
        return brush;
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        if (_engine != null)
        {
            return;
        }

        _engine = new Engine(GameCanvas.ActualWidth, GameCanvas.ActualHeight);
        _engine.ObjectSpawned += OnObjectSpawned;
        _engine.ObjectRemoved += OnObjectRemoved;
        _engine.FrameUpdated += OnFrameUpdated;

        RestartGame();
    }

    protected override void OnClosed(EventArgs e)
    {
        if (_engine != null)
        {
            _engine.Stop();
            _engine.ObjectSpawned -= OnObjectSpawned;
            _engine.ObjectRemoved -= OnObjectRemoved;
            _engine.FrameUpdated -= OnFrameUpdated;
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
            Platform => new Rectangle
            {
                Width = obj.Width,
                Height = obj.Height,
                Fill = Brushes.Gray
            },
            _ => throw new NotSupportedException($"Неизвестный игровой объект: {obj.GetType().Name}")
        };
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