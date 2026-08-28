using MAUI.Material.Resources;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Platform;

namespace MAUI.Material;

/// <summary>A NavigationPage that applies Material app-bar theming.</summary>
public class MaterialNavigationPage : NavigationPage
{
    public static readonly BindableProperty AppBarColorProperty = BindableProperty.CreateAttached(
        "AppBarColor", typeof(Color), typeof(MaterialNavigationPage), default(Color), propertyChanged: OnPageStyleChanged);
    public static readonly BindableProperty AppBarTitleTextAlignmentProperty = BindableProperty.CreateAttached(
        "AppBarTitleTextAlignment", typeof(TextAlignment), typeof(MaterialNavigationPage), TextAlignment.Start, propertyChanged: OnPageStyleChanged);
    public static readonly BindableProperty AppBarTitleTextColorProperty = BindableProperty.CreateAttached(
        "AppBarTitleTextColor", typeof(Color), typeof(MaterialNavigationPage), default(Color), propertyChanged: OnPageStyleChanged);
    public static readonly BindableProperty AppBarTitleTextFontFamilyProperty = BindableProperty.CreateAttached(
        "AppBarTitleTextFontFamily", typeof(string), typeof(MaterialNavigationPage), default(string), propertyChanged: OnPageStyleChanged);
    public static readonly BindableProperty AppBarTitleTextFontSizeProperty = BindableProperty.CreateAttached(
        "AppBarTitleTextFontSize", typeof(double), typeof(MaterialNavigationPage), 20d, propertyChanged: OnPageStyleChanged);
    public static readonly BindableProperty AppBarElevationProperty = BindableProperty.CreateAttached(
        "AppBarElevation", typeof(double), typeof(MaterialNavigationPage), 4d, propertyChanged: OnPageStyleChanged);
    public static readonly BindableProperty StatusBarColorProperty = BindableProperty.CreateAttached(
        "StatusBarColor", typeof(Color), typeof(MaterialNavigationPage), default(Color), propertyChanged: OnPageStyleChanged);

    public MaterialNavigationPage(Page rootPage) : base(rootPage)
    {
        Pushed += (_, args) => UpdatePage(args.Page);
        Popped += (_, _) => UpdatePage(CurrentPage);
        PoppedToRoot += (_, _) => UpdatePage(CurrentPage);
        UpdatePage(rootPage);
    }

    public static Color? GetAppBarColor(BindableObject view) => (Color?)view.GetValue(AppBarColorProperty);
    public static void SetAppBarColor(BindableObject view, Color? value) => view.SetValue(AppBarColorProperty, value);
    public static TextAlignment GetAppBarTitleTextAlignment(BindableObject view) => (TextAlignment)view.GetValue(AppBarTitleTextAlignmentProperty);
    public static void SetAppBarTitleTextAlignment(BindableObject view, TextAlignment value) => view.SetValue(AppBarTitleTextAlignmentProperty, value);
    public static Color? GetAppBarTitleTextColor(BindableObject view) => (Color?)view.GetValue(AppBarTitleTextColorProperty);
    public static void SetAppBarTitleTextColor(BindableObject view, Color? value) => view.SetValue(AppBarTitleTextColorProperty, value);
    public static string? GetAppBarTitleTextFontFamily(BindableObject view) => (string?)view.GetValue(AppBarTitleTextFontFamilyProperty);
    public static void SetAppBarTitleTextFontFamily(BindableObject view, string? value) => view.SetValue(AppBarTitleTextFontFamilyProperty, value);
    public static double GetAppBarTitleTextFontSize(BindableObject view) => (double)view.GetValue(AppBarTitleTextFontSizeProperty);
    public static void SetAppBarTitleTextFontSize(BindableObject view, double value) => view.SetValue(AppBarTitleTextFontSizeProperty, value);
    public static double GetAppBarElevation(BindableObject view) => (double)view.GetValue(AppBarElevationProperty);
    public static void SetAppBarElevation(BindableObject view, double value) => view.SetValue(AppBarElevationProperty, value);
    public static Color? GetStatusBarColor(BindableObject view) => (Color?)view.GetValue(StatusBarColorProperty);
    public static void SetStatusBarColor(BindableObject view, Color? value) => view.SetValue(StatusBarColorProperty, value);

    public void ForceUpdateCurrentPage() => UpdatePage(CurrentPage);

    protected override void OnHandlerChanged()
    {
        base.OnHandlerChanged();
        if (Handler is not null)
        {
            ApplyPlatformAppearance(CurrentPage);
        }
    }

    private void UpdatePage(Page page)
    {
        page.PropertyChanged -= PagePropertyChanged;
        page.PropertyChanged += PagePropertyChanged;
        if (page.BackgroundColor is null)
        {
            page.SetDynamicResource(Page.BackgroundColorProperty, MaterialConstants.Color.Background);
        }
        var barColor = GetAppBarColor(page);
        if (barColor is null)
        {
            SetDynamicResource(BarBackgroundColorProperty, MaterialConstants.Color.Primary);
        }
        else
        {
            BarBackgroundColor = barColor;
        }

        var textColor = GetAppBarTitleTextColor(page);
        if (textColor is null)
        {
            SetDynamicResource(BarTextColorProperty, MaterialConstants.Color.OnPrimary);
        }
        else
        {
            BarTextColor = textColor;
        }

        var title = new MaterialLabel
        {
            Text = page.Title,
            TypeScale = MaterialTypeScale.H6,
            FontSize = GetAppBarTitleTextFontSize(page),
            HorizontalTextAlignment = GetAppBarTitleTextAlignment(page),
            VerticalTextAlignment = TextAlignment.Center,
            HorizontalOptions = LayoutOptions.Fill,
            VerticalOptions = LayoutOptions.Fill
        };
        if (GetAppBarTitleTextFontFamily(page) is { Length: > 0 } fontFamily)
        {
            title.FontFamily = fontFamily;
        }
        if (textColor is null)
        {
            title.SetDynamicResource(Label.TextColorProperty, MaterialConstants.Color.OnPrimary);
        }
        else
        {
            title.TextColor = textColor;
        }
        SetTitleView(page, title);
        SetBackButtonTitle(page, string.Empty);
        ApplyPlatformAppearance(page);
    }

    private void PagePropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (sender is Page page && e.PropertyName == nameof(Page.Title))
        {
            UpdatePage(page);
        }
    }

    private static void OnPageStyleChanged(BindableObject bindable, object oldValue, object newValue)
    {
        if (bindable is Page page && page.Parent is MaterialNavigationPage navigation)
        {
            navigation.UpdatePage(page);
        }
    }

    private void ApplyPlatformAppearance(Page page)
    {
#if ANDROID
        if (Handler?.PlatformView is Android.Views.View nativeView)
        {
            nativeView.Elevation = (float)GetAppBarElevation(page);
        }
        if (GetStatusBarColor(page) is { } statusColor && Microsoft.Maui.ApplicationModel.Platform.CurrentActivity?.Window is { } window)
        {
#pragma warning disable CA1422
            window.SetStatusBarColor(statusColor.ToPlatform());
#pragma warning restore CA1422
        }
#elif IOS || MACCATALYST
        if (Handler?.PlatformView is UIKit.UINavigationController controller)
        {
            var elevation = GetAppBarElevation(page);
            controller.NavigationBar.Layer.ShadowColor = UIKit.UIColor.Black.CGColor;
            controller.NavigationBar.Layer.ShadowOpacity = elevation <= 0 ? 0 : .2f;
            controller.NavigationBar.Layer.ShadowRadius = (nfloat)Math.Max(1, elevation);
            controller.NavigationBar.Layer.ShadowOffset = new CoreGraphics.CGSize(0, Math.Max(1, elevation / 2));
        }
#endif
    }
}
