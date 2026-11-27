using System.Windows;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Kursovaya;

public class VisualFactory
{
    public UIElement Create(GameObject obj)
    {
        return obj switch
        {
            Player => new Ellipse { Width = obj.Width, Height = obj.Height, Fill = Brushes.Yellow },
            StandardPlatform => CreateRect(obj, Brushes.Gray),
            MovingPlatform => CreateRect(obj, Brushes.Coral),
            JumpboostPlatform => CreateRect(obj, Brushes.DarkMagenta),
            BreakablePlatform => CreateRect(obj, Brushes.LightSlateGray),
            _ => CreateRect(obj, Brushes.Red)
        };
    }

    private static Rectangle CreateRect(GameObject obj, Brush fill) => new()
    {
        Width = obj.Width,
        Height = obj.Height,
        Fill = fill
    };
}