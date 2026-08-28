using MAUI.Material.Resources;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;

namespace MAUI.Material;

/// <summary>Places a small status or count badge over arbitrary content.</summary>
[ContentProperty(nameof(Content))]
public class MaterialBadge : Grid
{
    public static readonly BindableProperty ContentProperty = BindableProperty.Create(
        nameof(Content), typeof(View), typeof(MaterialBadge), propertyChanged: OnContentChanged);
    public static readonly BindableProperty TextProperty = BindableProperty.Create(
        nameof(Text), typeof(string), typeof(MaterialBadge), string.Empty, propertyChanged: OnBadgeChanged);
    public static readonly BindableProperty BadgeColorProperty = BindableProperty.Create(
        nameof(BadgeColor), typeof(Color), typeof(MaterialBadge), default(Color), propertyChanged: OnBadgeChanged);
    public static readonly BindableProperty TextColorProperty = BindableProperty.Create(
        nameof(TextColor), typeof(Color), typeof(MaterialBadge), Colors.White, propertyChanged: OnBadgeChanged);
    public static readonly BindableProperty IsBadgeVisibleProperty = BindableProperty.Create(
        nameof(IsBadgeVisible), typeof(bool), typeof(MaterialBadge), true, propertyChanged: OnBadgeChanged);

    private readonly ContentView _host = new()
    {
        HorizontalOptions = LayoutOptions.Center,
        VerticalOptions = LayoutOptions.Center
    };
    private readonly Border _badge;
    private readonly MaterialLabel _label;

    public MaterialBadge()
    {
        HorizontalOptions = LayoutOptions.Center;
        VerticalOptions = LayoutOptions.Center;
        Padding = new Thickness(0, 6, 6, 0);

        _label = new MaterialLabel
        {
            TypeScale = MaterialTypeScale.Caption,
            FontSize = 10,
            HorizontalTextAlignment = TextAlignment.Center,
            VerticalTextAlignment = TextAlignment.Center,
            MinimumWidthRequest = 18,
            HeightRequest = 18,
            Padding = new Thickness(4, 0)
        };
        _badge = new Border
        {
            Content = _label,
            StrokeThickness = 0,
            StrokeShape = new RoundRectangle { CornerRadius = new CornerRadius(9) },
            HorizontalOptions = LayoutOptions.End,
            VerticalOptions = LayoutOptions.Start,
            MinimumWidthRequest = 18,
            HeightRequest = 18,
            TranslationX = 4,
            TranslationY = -4,
            ZIndex = 1,
            InputTransparent = true
        };
        Children.Add(_host);
        Children.Add(_badge);
        Refresh();
    }

    public View? Content { get => (View?)GetValue(ContentProperty); set => SetValue(ContentProperty, value); }
    public string Text { get => (string)GetValue(TextProperty); set => SetValue(TextProperty, value); }
    public Color? BadgeColor { get => (Color?)GetValue(BadgeColorProperty); set => SetValue(BadgeColorProperty, value); }
    public Color TextColor { get => (Color)GetValue(TextColorProperty); set => SetValue(TextColorProperty, value); }
    public bool IsBadgeVisible { get => (bool)GetValue(IsBadgeVisibleProperty); set => SetValue(IsBadgeVisibleProperty, value); }

    private static void OnContentChanged(BindableObject bindable, object oldValue, object newValue) =>
        ((MaterialBadge)bindable)._host.Content = (View?)newValue;

    private static void OnBadgeChanged(BindableObject bindable, object oldValue, object newValue) =>
        ((MaterialBadge)bindable).Refresh();

    private void Refresh()
    {
        _label.Text = Text;
        _label.TextColor = TextColor;
        _badge.IsVisible = IsBadgeVisible;
        if (BadgeColor is null)
        {
            _badge.SetDynamicResource(VisualElement.BackgroundColorProperty, MaterialConstants.Color.Error);
        }
        else
        {
            _badge.BackgroundColor = BadgeColor;
        }
    }
}
