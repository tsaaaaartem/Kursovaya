using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Kursovaya;

public class AttemptMarkerRenderer
{
    private const double MarkerHalfHeight = 9.0;
    private const double VisibilityMargin = 30.0;

    private static readonly Brush BestBrush = CreateFrozenBrush("#FACC15");
    private static readonly Brush RegularTextBrush = CreateFrozenBrush("#CBD5E1");
    private static readonly Brush RegularLineBrush = CreateFrozenBrush("#64748B");

    private readonly Canvas _canvas;
    private readonly List<MarkerVisual> _markers = new();

    public AttemptMarkerRenderer(Canvas canvas)
    {
        _canvas = canvas;
    }

    public void SetAttempts(
        IReadOnlyList<AttemptRecord> attempts,
        AttemptRecord? bestAttempt,
        double followLineY,
        double cameraY,
        double screenHeight)
    {
        Clear();

        for (int i = 0; i < attempts.Count; i++)
        {
            AttemptRecord attempt = attempts[i];
            bool isBest = bestAttempt != null && attempt == bestAttempt;

            FrameworkElement element = CreateMarkerElement(attempt.Score, isBest);
            var transform = new TranslateTransform();
            element.RenderTransform = transform;

            Canvas.SetRight(element, 6);
            Canvas.SetTop(element, 0);

            double worldY = followLineY - attempt.Height;
            _markers.Add(new MarkerVisual(element, transform, worldY));
            _canvas.Children.Add(element);
        }

        Update(cameraY, screenHeight);
    }

    public void Update(double cameraY, double screenHeight)
    {
        for (int i = 0; i < _markers.Count; i++)
        {
            MarkerVisual marker = _markers[i];
            double screenY = marker.WorldY - cameraY;

            bool isVisible = screenY >= -VisibilityMargin &&
                             screenY <= screenHeight + VisibilityMargin;

            marker.Element.Visibility = isVisible ? Visibility.Visible : Visibility.Hidden;
            if (isVisible)
            {
                marker.Transform.Y = screenY - MarkerHalfHeight;
            }
        }
    }

    public void Clear()
    {
        _markers.Clear();
        _canvas.Children.Clear();
    }

    private static FrameworkElement CreateMarkerElement(int score, bool isBest)
    {
        var panel = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            VerticalAlignment = VerticalAlignment.Center
        };

        var label = new TextBlock
        {
            Text = isBest ? $"{score}" : score.ToString(),
            Foreground = isBest ? BestBrush : RegularTextBrush,
            FontSize = isBest ? 13 : 11,
            FontWeight = isBest ? FontWeights.Bold : FontWeights.SemiBold,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(0, 0, 6, 0)
        };

        var dash = new Rectangle
        {
            Width = isBest ? 30 : 20,
            Height = isBest ? 2.5 : 2,
            RadiusX = 1,
            RadiusY = 1,
            Fill = isBest ? BestBrush : RegularLineBrush,
            VerticalAlignment = VerticalAlignment.Center
        };

        panel.Children.Add(label);
        panel.Children.Add(dash);
        return panel;
    }

    private static SolidColorBrush CreateFrozenBrush(string hex)
    {
        var brush = (SolidColorBrush)new BrushConverter().ConvertFromString(hex)!;
        brush.Freeze();
        return brush;
    }

    private readonly record struct MarkerVisual(
        FrameworkElement Element,
        TranslateTransform Transform,
        double WorldY);
}