using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Kursovaya;

public class VisualFactory
{
    private const double PlayerVisualPadding = 15.0;
    private const double PlatformExtraWidth = 16.0;
    private const double PlatformExtraHeight = 14.0;
    private const double PlatformTopOffset = -4.0;

    private readonly Dictionary<string, BitmapImage?> _spriteCache = new();

    public UIElement Create(GameObject obj)
    {
        return obj switch
        {
            Player => CreateSprite(
                relativePath: "Assets/star.png",
                visualWidth: obj.Width + PlayerVisualPadding,
                visualHeight: obj.Height + PlayerVisualPadding,
                offsetX: -PlayerVisualPadding / 2.0,
                offsetY: -PlayerVisualPadding,
                fallback: () => new Ellipse { Width = obj.Width, Height = obj.Height, Fill = Brushes.Yellow }),

            StandardPlatform => CreatePlatformSprite(obj, "Assets/platform_standard.png", Brushes.Gray),
            MovingPlatform => CreatePlatformSprite(obj, "Assets/platform_moving.png", Brushes.Coral),
            JumpboostPlatform => CreatePlatformSprite(obj, "Assets/platform_jumpboost.png", Brushes.DarkMagenta),
            BreakablePlatform => CreatePlatformSprite(obj, "Assets/platform_breakable.png", Brushes.LightSlateGray),

            _ => CreateRect(obj, Brushes.Red)
        };
    }

    private UIElement CreatePlatformSprite(GameObject obj, string relativePath, Brush fallbackBrush)
    {
        return CreateSprite(
            relativePath: relativePath,
            visualWidth: obj.Width + PlatformExtraWidth,
            visualHeight: obj.Height + PlatformExtraHeight,
            offsetX: -PlatformExtraWidth / 2.0,
            offsetY: PlatformTopOffset,
            fallback: () => CreateRect(obj, fallbackBrush));
    }

    private UIElement CreateSprite(
        string relativePath,
        double visualWidth,
        double visualHeight,
        double offsetX,
        double offsetY,
        Func<UIElement> fallback)
    {
        BitmapImage? sprite = GetOrLoadSprite(relativePath, (int)Math.Ceiling(visualWidth * 2));
        if (sprite == null)
        {
            return fallback();
        }

        var image = new Image
        {
            Source = sprite,
            Width = visualWidth,
            Height = visualHeight,
            Stretch = Stretch.Uniform
        };

        Canvas.SetLeft(image, offsetX);
        Canvas.SetTop(image, offsetY);

        RenderOptions.SetBitmapScalingMode(image, BitmapScalingMode.HighQuality);
        return image;
    }

    private BitmapImage? GetOrLoadSprite(string relativePath, int decodePixelWidth)
    {
        if (_spriteCache.TryGetValue(relativePath, out BitmapImage? cached))
        {
            return cached;
        }

        BitmapImage? loaded = LoadImage($"pack://application:,,,/{relativePath}", decodePixelWidth);
        _spriteCache[relativePath] = loaded;
        return loaded;
    }

    private static BitmapImage? LoadImage(string packUri, int decodePixelWidth)
    {
        try
        {
            var bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.UriSource = new Uri(packUri, UriKind.Absolute);
            bitmap.DecodePixelWidth = decodePixelWidth;
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.EndInit();
            bitmap.Freeze();
            return bitmap;
        }
        catch (Exception ex) when (ex is IOException or UriFormatException or NotSupportedException)
        {
            return null;
        }
    }

    private static Rectangle CreateRect(GameObject obj, Brush fill) => new()
    {
        Width = obj.Width,
        Height = obj.Height,
        Fill = fill
    };
}