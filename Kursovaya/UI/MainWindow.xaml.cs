using System.IO;
using System.Windows;
using System.Windows.Input;

namespace Kursovaya;

public partial class MainWindow : Window
{
    private const int MaxDisplayedRecords = 10;

    private Engine? _engine;
    private CanvasRenderer? _renderer;
    private AttemptMarkerRenderer? _markerRenderer;
    private RecordManager? _recordManager;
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

        string recordsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "records.json");
        _recordManager = new RecordManager(recordsPath);
        _renderer = new CanvasRenderer(GameCanvas, new VisualFactory());
        _markerRenderer = new AttemptMarkerRenderer(MarkersCanvas);
        _gameLoop = new GameLoop();
        _engine = new Engine(GameCanvas.ActualWidth, GameCanvas.ActualHeight);

        _gameLoop.Tick += _engine.Tick;
        _engine.ObjectSpawned += OnObjectSpawned;
        _engine.ObjectRemoved += _renderer.Remove;
        _engine.FrameUpdated += OnFrameUpdated;
        _engine.ScoreUpdated += OnScoreUpdated;
        _engine.GameStarted += OnGameStarted;
        _engine.GameOver += OnGameOver;

        ShowStartMenu();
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

    private void StartNewGame()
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

    private void MenuActionButton_Click(object sender, RoutedEventArgs e)
    {
        StartNewGame();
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
        _markerRenderer?.Update(_engine.CameraY, _engine.ScreenHeight);
    }

    private void OnGameStarted()
    {
        MenuOverlay.Visibility = Visibility.Collapsed;
        ScoreTextBlock.Visibility = Visibility.Visible;

        if (_engine != null && _recordManager != null && _markerRenderer != null)
        {
            _markerRenderer.SetAttempts(
                _recordManager.GetDisplayMarkers(),
                _recordManager.BestAttempt,
                _engine.CameraFollowLineY,
                _engine.CameraY,
                _engine.ScreenHeight);
        }

        _gameLoop?.Start();
    }

    private void OnGameOver(int finalScore)
    {
        _gameLoop?.Stop();

        if (_engine == null || _recordManager == null)
        {
            return;
        }

        int previousBest = _recordManager.BestAttempt?.Score ?? 0;
        AttemptRecord? savedAttempt = _recordManager.AddAttempt(finalScore, _engine.TotalHeight);
        bool isNewRecord = finalScore > 0 && finalScore > previousBest;

        ShowGameOverMenu(finalScore, savedAttempt, isNewRecord);
    }

    private void ShowStartMenu()
    {
        MenuTitleTextBlock.Text = "StarJump";
        FinalScoreTextBlock.Visibility = Visibility.Collapsed;
        NewRecordTextBlock.Visibility = Visibility.Collapsed;
        MenuActionButton.Content = "Играть (Пробел)";
        ScoreTextBlock.Visibility = Visibility.Collapsed;

        UpdateRecordsList(currentAttempt: null);
        MenuOverlay.Visibility = Visibility.Visible;

        Focus();
        Keyboard.Focus(this);
    }

    private void ShowGameOverMenu(int finalScore, AttemptRecord? currentAttempt, bool isNewRecord)
    {
        MenuTitleTextBlock.Text = "Игра окончена";
        FinalScoreTextBlock.Text = $"Ваш счёт: {finalScore}";
        FinalScoreTextBlock.Visibility = Visibility.Visible;
        NewRecordTextBlock.Visibility = isNewRecord ? Visibility.Visible : Visibility.Collapsed;
        MenuActionButton.Content = "Играть снова (Пробел)";

        UpdateRecordsList(currentAttempt);
        MenuOverlay.Visibility = Visibility.Visible;
    }

    private void UpdateRecordsList(AttemptRecord? currentAttempt)
    {
        if (_recordManager == null)
        {
            return;
        }

        IReadOnlyList<AttemptRecord> topRecords = _recordManager.GetTopRecords(MaxDisplayedRecords);
        var items = new List<RecordDisplayItem>(topRecords.Count);

        for (int i = 0; i < topRecords.Count; i++)
        {
            AttemptRecord record = topRecords[i];
            items.Add(new RecordDisplayItem(
                $"#{i + 1}",
                record.Score,
                record.Date.ToString("dd.MM HH:mm"),
                currentAttempt != null && record == currentAttempt,
                i == 0));
        }

        RecordsList.ItemsSource = items;
        NoRecordsTextBlock.Visibility = items.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
    }

    private void OnScoreUpdated(int score)
    {
        ScoreTextBlock.Text = $"Счёт: {score}";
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
            StartNewGame();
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

    private sealed record RecordDisplayItem(
        string RankText,
        int Score,
        string DateText,
        bool IsCurrent,
        bool IsBest);
}