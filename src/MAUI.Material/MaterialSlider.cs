using MAUI.Material.Resources;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace MAUI.Material;

/// <summary>A Material range slider with XF.Material-compatible property names.</summary>
public class MaterialSlider : Slider
{
    public static readonly BindableProperty MaxValueProperty = BindableProperty.Create(
        nameof(MaxValue), typeof(double), typeof(MaterialSlider), 100d,
        propertyChanged: static (b, _, value) => ((MaterialSlider)b).Maximum = (double)value);
    public static readonly BindableProperty MinValueProperty = BindableProperty.Create(
        nameof(MinValue), typeof(double), typeof(MaterialSlider), 0d,
        propertyChanged: static (b, _, value) => ((MaterialSlider)b).Minimum = (double)value);
    public static readonly BindableProperty TrackColorProperty = BindableProperty.Create(
        nameof(TrackColor), typeof(Color), typeof(MaterialSlider), Colors.Black,
        propertyChanged: static (b, _, value) => ((MaterialSlider)b).ApplyTrackColor((Color)value));
    public static readonly BindableProperty ValueChangedCommandProperty = BindableProperty.Create(
        nameof(ValueChangedCommand), typeof(Command<double>), typeof(MaterialSlider));

    public MaterialSlider()
    {
        HeightRequest = 40;
        Minimum = MinValue;
        Maximum = MaxValue;
        SetDynamicResource(ThumbColorProperty, MaterialConstants.Color.Secondary);
        SetDynamicResource(TrackColorProperty, MaterialConstants.Color.Secondary);
        ValueChanged += (_, args) => ValueChangedCommand?.Execute(args.NewValue);
    }

    public double MaxValue { get => (double)GetValue(MaxValueProperty); set => SetValue(MaxValueProperty, value); }
    public double MinValue { get => (double)GetValue(MinValueProperty); set => SetValue(MinValueProperty, value); }
    public Color TrackColor { get => (Color)GetValue(TrackColorProperty); set => SetValue(TrackColorProperty, value); }
    public Command<double>? ValueChangedCommand { get => (Command<double>?)GetValue(ValueChangedCommandProperty); set => SetValue(ValueChangedCommandProperty, value); }

    private void ApplyTrackColor(Color color)
    {
        MinimumTrackColor = color;
        MaximumTrackColor = color.WithAlpha(0.24f);
    }
}
