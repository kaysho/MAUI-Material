using Microsoft.Maui.Hosting;
using Microsoft.Maui.Handlers;
using SkiaSharp.Views.Maui.Controls.Hosting;

namespace MAUI.Material;

/// <summary>Registers MAUI.Material and the handlers required by its controls.</summary>
public static class MaterialAppBuilderExtensions
{
    /// <summary>
    /// Registers the platform handlers used by MAUI.Material, including the SkiaSharp
    /// handler required by Lottie loading dialogs.
    /// </summary>
    public static MauiAppBuilder UseMauiMaterial(this MauiAppBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.UseSkiaSharp();
        builder.ConfigureFonts(fonts =>
        {
            var assembly = typeof(MaterialAppBuilderExtensions).Assembly;
            const string resourceName = "MAUI.Material.Resources.Fonts.materialicons.ttf";
            fonts.AddEmbeddedResourceFont(assembly, resourceName, MaterialIcons.FontFamily);
            fonts.AddEmbeddedResourceFont(assembly, resourceName, "MaterialIcons");
        });
        ImageHandler.Mapper.AppendToMapping(
            nameof(MaterialIcon.TintColor),
            static (handler, image) => MaterialIcon.MapTintColor((ImageHandler)handler, (Image)image));
        ImageHandler.Mapper.AppendToMapping(
            nameof(Image.Source),
            static (handler, image) => MaterialIcon.MapTintColor((ImageHandler)handler, (Image)image));

        EntryHandler.Mapper.AppendToMapping("MaterialBorderlessEntry", static (handler, view) =>
        {
            if (view is MaterialBorderlessEntry)
            {
#if ANDROID
                handler.PlatformView.Background = null;
                handler.PlatformView.SetBackgroundColor(Android.Graphics.Color.Transparent);
                handler.PlatformView.BackgroundTintList = Android.Content.Res.ColorStateList.ValueOf(Android.Graphics.Color.Transparent);
#elif IOS || MACCATALYST
                handler.PlatformView.BorderStyle = UIKit.UITextBorderStyle.None;
#elif WINDOWS
                handler.PlatformView.BorderThickness = new Microsoft.UI.Xaml.Thickness(0);
#endif
            }
        });

        DatePickerHandler.Mapper.AppendToMapping("MaterialDatePicker", static (handler, view) =>
        {
            if (view is MaterialDatePicker)
            {
#if ANDROID
                handler.PlatformView.Background = null;
                handler.PlatformView.SetBackgroundColor(Android.Graphics.Color.Transparent);
                handler.PlatformView.BackgroundTintList = Android.Content.Res.ColorStateList.ValueOf(Android.Graphics.Color.Transparent);
#elif IOS || MACCATALYST
                handler.PlatformView.BackgroundColor = UIKit.UIColor.Clear;
                handler.PlatformView.Layer.BorderWidth = 0;
#elif WINDOWS
                handler.PlatformView.BorderThickness = new Microsoft.UI.Xaml.Thickness(0);
#endif
            }
        });

        TimePickerHandler.Mapper.AppendToMapping("MaterialTimePicker", static (handler, view) =>
        {
            if (view is MaterialTimePicker)
            {
#if ANDROID
                handler.PlatformView.Background = null;
                handler.PlatformView.SetBackgroundColor(Android.Graphics.Color.Transparent);
                handler.PlatformView.BackgroundTintList = Android.Content.Res.ColorStateList.ValueOf(Android.Graphics.Color.Transparent);
#elif IOS || MACCATALYST
                handler.PlatformView.BackgroundColor = UIKit.UIColor.Clear;
                handler.PlatformView.Layer.BorderWidth = 0;
#elif WINDOWS
                handler.PlatformView.BorderThickness = new Microsoft.UI.Xaml.Thickness(0);
#endif
            }
        });

        return builder;
    }
}
