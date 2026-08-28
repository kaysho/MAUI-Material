using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Handlers;
using Microsoft.Maui.Platform;

namespace MAUI.Material;

/// <summary>An image icon with a platform-native tint color.</summary>
public class MaterialIcon : Image, IMaterialTintableControl
{
    public const string FontFamily = MaterialIcons.FontFamily;

    public static readonly BindableProperty TintColorProperty = BindableProperty.Create(
        nameof(TintColor), typeof(Color), typeof(MaterialIcon), default(Color),
        propertyChanged: static (bindable, _, value) => ((MaterialIcon)bindable).OnTintColorChanged((Color?)value));

    public Color? TintColor
    {
        get => (Color?)GetValue(TintColorProperty);
        set => SetValue(TintColorProperty, value);
    }

    internal static void MapTintColor(ImageHandler handler, Image image)
    {
        if (image is MaterialIcon icon)
        {
            ApplyPlatformTint(handler, icon);
        }
    }

    protected override void OnPropertyChanged(string? propertyName = null)
    {
        base.OnPropertyChanged(propertyName);
        if (propertyName == nameof(Source) && Source is FontImageSource fontImage && TintColor is not null)
        {
            fontImage.Color = TintColor;
        }
    }

    private void OnTintColorChanged(Color? color)
    {
        if (Source is FontImageSource fontImage)
        {
            fontImage.Color = color;
        }
        Handler?.UpdateValue(nameof(TintColor));
    }

    private static void ApplyPlatformTint(ImageHandler handler, MaterialIcon icon)
    {
#if ANDROID
        if (icon.TintColor is { } androidColor)
        {
            handler.PlatformView.SetColorFilter(androidColor.ToPlatform(), Android.Graphics.PorterDuff.Mode.SrcIn);
        }
        else
        {
            handler.PlatformView.ClearColorFilter();
        }
#elif IOS || MACCATALYST
        if (handler.PlatformView.Image is { } image)
        {
            handler.PlatformView.Image = image.ImageWithRenderingMode(UIKit.UIImageRenderingMode.AlwaysTemplate);
        }
        handler.PlatformView.TintColor = icon.TintColor?.ToPlatform();
#endif
    }
}
