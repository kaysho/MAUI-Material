using MAUI.Material.Resources;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;

namespace MAUI.Material;

/// <summary>A themed Material surface with configurable shape and elevation.</summary>
public class MaterialSurface : Border
{
    public static readonly BindableProperty ElevationProperty = BindableProperty.Create(
        nameof(Elevation), typeof(double), typeof(MaterialSurface), 1d, propertyChanged: OnShadowPropertyChanged);
    public static readonly BindableProperty CornerRadiusProperty = BindableProperty.Create(
        nameof(CornerRadius), typeof(double), typeof(MaterialSurface), 4d, propertyChanged: OnCornerRadiusChanged);
    public static readonly BindableProperty ShadowColorProperty = BindableProperty.Create(
        nameof(ShadowColor), typeof(Color), typeof(MaterialSurface), Colors.Black, propertyChanged: OnShadowPropertyChanged);
    public static readonly BindableProperty ShadowOpacityProperty = BindableProperty.Create(
        nameof(ShadowOpacity), typeof(float), typeof(MaterialSurface), .2f, propertyChanged: OnShadowPropertyChanged);
    public static readonly BindableProperty ShadowOffsetProperty = BindableProperty.Create(
        nameof(ShadowOffset), typeof(Point), typeof(MaterialSurface), new Point(0, 2), propertyChanged: OnShadowPropertyChanged);
    public static readonly BindableProperty ShadowRadiusProperty = BindableProperty.Create(
        nameof(ShadowRadius), typeof(float), typeof(MaterialSurface), 8f, propertyChanged: OnShadowPropertyChanged);

    public MaterialSurface()
    {
        SetDynamicResource(BackgroundColorProperty, MaterialConstants.Color.Surface);
        StrokeThickness = 0;
        UpdateShape();
        UpdateShadow();
    }

    public double Elevation { get => (double)GetValue(ElevationProperty); set => SetValue(ElevationProperty, value); }
    public double CornerRadius { get => (double)GetValue(CornerRadiusProperty); set => SetValue(CornerRadiusProperty, value); }
    public Color ShadowColor { get => (Color)GetValue(ShadowColorProperty); set => SetValue(ShadowColorProperty, value); }
    public float ShadowOpacity { get => (float)GetValue(ShadowOpacityProperty); set => SetValue(ShadowOpacityProperty, value); }
    public Point ShadowOffset { get => (Point)GetValue(ShadowOffsetProperty); set => SetValue(ShadowOffsetProperty, value); }
    public float ShadowRadius { get => (float)GetValue(ShadowRadiusProperty); set => SetValue(ShadowRadiusProperty, value); }

    private static void OnCornerRadiusChanged(BindableObject bindable, object oldValue, object newValue) =>
        ((MaterialSurface)bindable).UpdateShape();

    private static void OnShadowPropertyChanged(BindableObject bindable, object oldValue, object newValue) =>
        ((MaterialSurface)bindable).UpdateShadow();

    private void UpdateShape() => StrokeShape = new RoundRectangle { CornerRadius = new CornerRadius(CornerRadius) };

    private void UpdateShadow()
    {
        if (Elevation <= 0)
        {
            ClearValue(ShadowProperty);
            return;
        }

        var scale = Math.Max(1, Elevation);
        Shadow = new Shadow
        {
            Brush = ShadowColor,
            Offset = new Point(ShadowOffset.X, ShadowOffset.Y * scale / 2),
            Radius = Math.Max(ShadowRadius, (float)(scale * 2)),
            Opacity = ShadowOpacity
        };
    }
}

/// <summary>Compatibility alias for the Xamarin.Forms shadow surface.</summary>
public class DropShadowView : MaterialSurface
{
    public static readonly BindableProperty OffsetXProperty = BindableProperty.Create(
        nameof(OffsetX), typeof(double), typeof(DropShadowView), 0d, propertyChanged: OnLegacyShadowChanged);
    public static readonly BindableProperty OffsetYProperty = BindableProperty.Create(
        nameof(OffsetY), typeof(double), typeof(DropShadowView), 2d, propertyChanged: OnLegacyShadowChanged);
    public static readonly BindableProperty BlurRadiusProperty = BindableProperty.Create(
        nameof(BlurRadius), typeof(double), typeof(DropShadowView), 36d, propertyChanged: OnLegacyShadowChanged);
    public static readonly BindableProperty SurfaceColorProperty = BindableProperty.Create(
        nameof(SurfaceColor), typeof(Color), typeof(DropShadowView), default(Color), propertyChanged: OnSurfaceColorChanged);

    public double OffsetX { get => (double)GetValue(OffsetXProperty); set => SetValue(OffsetXProperty, value); }
    public double OffsetY { get => (double)GetValue(OffsetYProperty); set => SetValue(OffsetYProperty, value); }
    public double BlurRadius { get => (double)GetValue(BlurRadiusProperty); set => SetValue(BlurRadiusProperty, value); }
    public Color? SurfaceColor { get => (Color?)GetValue(SurfaceColorProperty); set => SetValue(SurfaceColorProperty, value); }

    private static void OnLegacyShadowChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var view = (DropShadowView)bindable;
        view.ShadowOffset = new Point(view.OffsetX, view.OffsetY);
        view.ShadowRadius = (float)view.BlurRadius;
    }

    private static void OnSurfaceColorChanged(BindableObject bindable, object oldValue, object newValue)
    {
        if (newValue is Color color)
        {
            ((DropShadowView)bindable).BackgroundColor = color;
        }
    }
}
