using MAUI.Material.Resources;

namespace MAUI.Material;

public enum MaterialDividerOrientation { Horizontal, Vertical }

/// <summary>A low-emphasis separator between related content groups.</summary>
public class MaterialDivider : BoxView
{
    public static readonly BindableProperty OrientationProperty = BindableProperty.Create(
        nameof(Orientation), typeof(MaterialDividerOrientation), typeof(MaterialDivider), MaterialDividerOrientation.Horizontal,
        propertyChanged: static (bindable, _, _) => ((MaterialDivider)bindable).Refresh());
    public static readonly BindableProperty ThicknessProperty = BindableProperty.Create(
        nameof(Thickness), typeof(double), typeof(MaterialDivider), 1d,
        propertyChanged: static (bindable, _, _) => ((MaterialDivider)bindable).Refresh());

    public MaterialDivider()
    {
        Opacity = .12;
        SetDynamicResource(ColorProperty, MaterialConstants.Color.OnSurface);
        Refresh();
    }

    public MaterialDividerOrientation Orientation { get => (MaterialDividerOrientation)GetValue(OrientationProperty); set => SetValue(OrientationProperty, value); }
    public double Thickness { get => (double)GetValue(ThicknessProperty); set => SetValue(ThicknessProperty, value); }

    private void Refresh()
    {
        if (Orientation == MaterialDividerOrientation.Horizontal)
        {
            HeightRequest = Thickness;
            WidthRequest = -1;
            HorizontalOptions = LayoutOptions.Fill;
        }
        else
        {
            WidthRequest = Thickness;
            HeightRequest = -1;
            VerticalOptions = LayoutOptions.Fill;
        }
    }
}
