using MAUI.Material.Resources;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;

namespace MAUI.Material;

public sealed class ActivatedEventArgs(bool value) : ToggledEventArgs(value);

/// <summary>A compact Material on/off switch.</summary>
public class MaterialSwitch : ContentView
{
    public static readonly BindableProperty ActiveTrackColorProperty = BindableProperty.Create(
        nameof(ActiveTrackColor), typeof(Color), typeof(MaterialSwitch), Color.FromArgb("#8A6200EE"),
        propertyChanged: static (b, _, _) => ((MaterialSwitch)b).UpdateVisualState(false));
    public static readonly BindableProperty ActiveThumbColorProperty = BindableProperty.Create(
        nameof(ActiveThumbColor), typeof(Color), typeof(MaterialSwitch), Color.FromArgb("#6200EE"),
        propertyChanged: static (b, _, _) => ((MaterialSwitch)b).UpdateVisualState(false));
    public static readonly BindableProperty InactiveTrackColorProperty = BindableProperty.Create(
        nameof(InactiveTrackColor), typeof(Color), typeof(MaterialSwitch), Colors.LightGray,
        propertyChanged: static (b, _, _) => ((MaterialSwitch)b).UpdateVisualState(false));
    public static readonly BindableProperty InactiveThumColorProperty = BindableProperty.Create(
        nameof(InactiveThumbColor), typeof(Color), typeof(MaterialSwitch), Colors.White,
        propertyChanged: static (b, _, _) => ((MaterialSwitch)b).UpdateVisualState(false));
    public static readonly BindableProperty IsActivatedProperty = BindableProperty.Create(
        nameof(IsActivated), typeof(bool), typeof(MaterialSwitch), false, BindingMode.TwoWay,
        propertyChanged: static (b, _, _) => ((MaterialSwitch)b).OnActivatedChanged());

    private readonly Border _track;
    private readonly Border _thumb;

    public MaterialSwitch()
    {
        HeightRequest = 48;
        WidthRequest = 48;
        HorizontalOptions = LayoutOptions.Start;

        _track = new Border
        {
            WidthRequest = 36,
            HeightRequest = 14,
            StrokeThickness = 0,
            StrokeShape = new RoundRectangle { CornerRadius = new CornerRadius(7) },
            HorizontalOptions = LayoutOptions.Center,
            VerticalOptions = LayoutOptions.Center
        };
        _thumb = new Border
        {
            WidthRequest = 20,
            HeightRequest = 20,
            StrokeThickness = 0,
            StrokeShape = new RoundRectangle { CornerRadius = new CornerRadius(10) },
            Shadow = new Shadow { Brush = Colors.Black, Radius = 2, Opacity = 0.25f, Offset = new Point(0, 1) },
            HorizontalOptions = LayoutOptions.Start,
            VerticalOptions = LayoutOptions.Center
        };
        Content = new Grid { WidthRequest = 36, HeightRequest = 36, Children = { _track, _thumb } };
        GestureRecognizers.Add(new TapGestureRecognizer
        {
            Command = new Command(() =>
            {
                if (IsEnabled)
                {
                    IsActivated = !IsActivated;
                }
            })
        });

        SetDynamicResource(ActiveThumbColorProperty, MaterialConstants.Color.Secondary);
        UpdateVisualState(false);
    }

    public event EventHandler<ActivatedEventArgs>? Activated;

    public Color ActiveTrackColor { get => (Color)GetValue(ActiveTrackColorProperty); set => SetValue(ActiveTrackColorProperty, value); }
    public Color ActiveThumbColor { get => (Color)GetValue(ActiveThumbColorProperty); set => SetValue(ActiveThumbColorProperty, value); }
    public Color InactiveTrackColor { get => (Color)GetValue(InactiveTrackColorProperty); set => SetValue(InactiveTrackColorProperty, value); }
    public Color InactiveThumbColor { get => (Color)GetValue(InactiveThumColorProperty); set => SetValue(InactiveThumColorProperty, value); }
    public bool IsActivated { get => (bool)GetValue(IsActivatedProperty); set => SetValue(IsActivatedProperty, value); }

    protected virtual void OnActivatedChanged()
    {
        Activated?.Invoke(this, new ActivatedEventArgs(IsActivated));
        UpdateVisualState(true);
    }

    protected override void OnPropertyChanged(string? propertyName = null)
    {
        base.OnPropertyChanged(propertyName);
        if (propertyName == nameof(IsEnabled))
        {
            Opacity = IsEnabled ? 1 : 0.38;
        }
    }

    private async void UpdateVisualState(bool animate)
    {
        _track.BackgroundColor = IsActivated ? ActiveTrackColor : InactiveTrackColor;
        _thumb.BackgroundColor = IsActivated ? ActiveThumbColor : InactiveThumbColor;
        var position = IsActivated ? 16d : 0d;
        if (animate)
        {
            await _thumb.TranslateToAsync(position, 0, IsActivated ? 150u : 100u, Easing.SinOut);
        }
        else
        {
            _thumb.TranslationX = position;
        }
    }
}
