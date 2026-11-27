using System.Windows;
using System.Windows.Input;

namespace Kursovaya;

public partial class MainWindow : Window
{
    private Engine? _engine;
    private CanvasRenderer? _renderer;
    private GameLoop? _gameLoop;

    private bool _leftPressed;
    private bool _rightPressed;

    public MainWindow()
    {
        InitializeComponent();
        Loaded += MainWindow_Loaded;
    }

    private void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        if (_engine != null)
        {
            return;
        }

        _renderer = new CanvasRenderer(GameCanvas, new VisualFactory());
        _gameLoop = new GameLoop();
        _engine = new Engine(GameCanvas.ActualWidth, GameCanvas.ActualHeight);

        _gameLoop.Tick += _engine.Tick;
        _engine.ObjectSpawned += OnObjectSpawned;
        _engine.ObjectRemoved += _renderer.Remove;
        _engine.FrameUpdated += OnFrameUpdated;
        _engine.ScoreUpdated += OnScoreUpdated;
        _engine.MultiplierUpdated += OnMultiplierUpdated;
        _engine.GameStarted += OnGameStarted;
        _engine.GameOver += OnGameOver;

        RestartGame();
    }

    protected override void OnClosed(EventArgs e)
    {
        _gameLoop?.Stop();

        if (_engine != null && _renderer != null && _gameLoop != null)
        {
            _engine.Stop();
            _gameLoop.Tick -= _engine.Tick;
            _engine.ObjectSpawned -= OnObjectSpawned;
            _engine.ObjectRemoved -= _renderer.Remove;
            _engine.FrameUpdated -= OnFrameUpdated;
            _engine.ScoreUpdated -= OnScoreUpdated;
            _engine.MultiplierUpdated -= OnMultiplierUpdated;
            _engine.GameStarted -= OnGameStarted;
            _engine.GameOver -= OnGameOver;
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
        if (_engine == null || _renderer == null)
        {
            return;
        }

        _renderer.Add(gameObject, _engine.CameraY);
    }

    private void OnFrameUpdated()
    {
        if (_engine == null || _renderer == null)
        {
            return;
        }

        _renderer.UpdateAll(_engine.CameraY);
    }

    private void OnGameStarted()
    {
        _gameLoop?.Start();
    }

    private void OnGameOver(int finalScore)
    {
        _gameLoop?.Stop();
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