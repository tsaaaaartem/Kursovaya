using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Kursovaya;

public class CanvasRenderer
{
    private readonly Canvas _canvas;
    private readonly VisualFactory _visualFactory;
    private readonly Dictionary<GameObject, (UIElement Element, TranslateTransform Transform)> _visuals = new();

    public CanvasRenderer(Canvas canvas, VisualFactory visualFactory)
    {
        _canvas = canvas;
        _visualFactory = visualFactory;
    }

    public void Add(GameObject obj, double cameraY)
    {
        UIElement element = _visualFactory.Create(obj);
        var transform = new TranslateTransform(obj.X, obj.Y - cameraY);
        element.RenderTransform = transform;
        Panel.SetZIndex(element, obj is Player ? 10 : 0);

        _visuals[obj] = (element, transform);
        _canvas.Children.Add(element);
    }

    public void Remove(GameObject obj)
    {
        if (_visuals.Remove(obj, out var visual))
        {
            _canvas.Children.Remove(visual.Element);
        }
    }

    public void UpdateAll(double cameraY)
    {
        foreach (var (obj, (_, transform)) in _visuals)
        {
            transform.X = obj.X;
            transform.Y = obj.Y - cameraY;
        }
    }
}