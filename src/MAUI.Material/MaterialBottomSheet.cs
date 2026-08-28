using MAUI.Material.Resources;
using Microsoft.Maui.Controls.Shapes;

namespace MAUI.Material;

/// <summary>An in-page modal bottom sheet with a dismissible scrim.</summary>
public class MaterialBottomSheet : ContentView
{
    public static readonly BindableProperty SheetContentProperty = BindableProperty.Create(
        nameof(SheetContent), typeof(View), typeof(MaterialBottomSheet), propertyChanged: OnSheetContentChanged);
    public static readonly BindableProperty IsOpenProperty = BindableProperty.Create(
        nameof(IsOpen), typeof(bool), typeof(MaterialBottomSheet), false, BindingMode.TwoWay, propertyChanged: OnIsOpenChanged);
    public static readonly BindableProperty CloseOnScrimTappedProperty = BindableProperty.Create(
        nameof(CloseOnScrimTapped), typeof(bool), typeof(MaterialBottomSheet), true);

    private readonly Grid _root;
    private readonly MaterialSurface _sheet;

    public MaterialBottomSheet()
    {
        HorizontalOptions = LayoutOptions.Fill;
        VerticalOptions = LayoutOptions.Fill;
        ZIndex = 100;
        var scrim = new BoxView { Color = Colors.Black, Opacity = .32 };
        var tap = new TapGestureRecognizer();
        tap.Tapped += (_, _) => { if (CloseOnScrimTapped) IsOpen = false; };
        scrim.GestureRecognizers.Add(tap);
        _sheet = new MaterialSurface
        {
            CornerRadius = 24,
            Elevation = 8,
            Padding = 24,
            MinimumHeightRequest = 120,
            HorizontalOptions = LayoutOptions.Fill,
            VerticalOptions = LayoutOptions.End,
            StrokeShape = new RoundRectangle { CornerRadius = new CornerRadius(24, 24, 0, 0) }
        };
        _root = new Grid { Children = { scrim, _sheet } };
        Content = _root;
        IsVisible = false;
    }

    public event EventHandler? Opened;
    public event EventHandler? Closed;
    public View? SheetContent { get => (View?)GetValue(SheetContentProperty); set => SetValue(SheetContentProperty, value); }
    public bool IsOpen { get => (bool)GetValue(IsOpenProperty); set => SetValue(IsOpenProperty, value); }
    public bool CloseOnScrimTapped { get => (bool)GetValue(CloseOnScrimTappedProperty); set => SetValue(CloseOnScrimTappedProperty, value); }

    public void Open() => IsOpen = true;
    public void Close() => IsOpen = false;

    private static void OnSheetContentChanged(BindableObject bindable, object oldValue, object newValue) =>
        ((MaterialBottomSheet)bindable)._sheet.Content = (View?)newValue;

    private static async void OnIsOpenChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var sheet = (MaterialBottomSheet)bindable;
        if ((bool)newValue)
        {
            sheet.IsVisible = true;
            sheet.Opacity = 0;
            sheet._sheet.TranslationY = Math.Max(sheet.Height, 400);
            await Task.WhenAll(
                sheet.FadeToAsync(1, 160, Easing.CubicOut),
                sheet._sheet.TranslateToAsync(0, 0, 240, Easing.CubicOut));
            sheet.Opened?.Invoke(sheet, EventArgs.Empty);
        }
        else if (sheet.IsVisible)
        {
            await Task.WhenAll(
                sheet.FadeToAsync(0, 140, Easing.CubicIn),
                sheet._sheet.TranslateToAsync(0, Math.Max(sheet.Height, 400), 180, Easing.CubicIn));
            sheet.IsVisible = false;
            sheet.Closed?.Invoke(sheet, EventArgs.Empty);
        }
    }
}
