using System.Windows.Input;
using MAUI.Material.Resources;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;

namespace MAUI.Material;

/// <summary>A surface that groups content and actions relating to a single topic.</summary>
public class MaterialCard : Border
{
    public static readonly BindableProperty ClickCommandParameterProperty = BindableProperty.Create(
        nameof(ClickCommandParameter), typeof(object), typeof(MaterialCard));

    public static readonly BindableProperty ClickCommandProperty = BindableProperty.Create(
        nameof(ClickCommand), typeof(ICommand), typeof(MaterialCard));

    public static readonly BindableProperty ElevationProperty = BindableProperty.Create(
        nameof(Elevation), typeof(double), typeof(MaterialCard), 1.0,
        propertyChanged: static (bindable, _, _) => ((MaterialCard)bindable).UpdateShadow());

    public static readonly BindableProperty IsClickableProperty = BindableProperty.Create(
        nameof(IsClickable), typeof(bool), typeof(MaterialCard), false,
        propertyChanged: static (bindable, _, value) => ((MaterialCard)bindable).UpdateClickability((bool)value));

    public static readonly BindableProperty CornerRadiusProperty = BindableProperty.Create(
        nameof(CornerRadius), typeof(float), typeof(MaterialCard), 4f,
        propertyChanged: static (bindable, _, value) =>
            ((MaterialCard)bindable).StrokeShape = new RoundRectangle { CornerRadius = new CornerRadius((float)value) });

    public static readonly BindableProperty BorderColorProperty = BindableProperty.Create(
        nameof(BorderColor), typeof(Color), typeof(MaterialCard), default(Color),
        propertyChanged: static (bindable, _, value) => ((MaterialCard)bindable).Stroke = (Color?)value);

    public static readonly BindableProperty HasShadowProperty = BindableProperty.Create(
        nameof(HasShadow), typeof(bool), typeof(MaterialCard), false,
        coerceValue: static (_, _) => false);

    private readonly TapGestureRecognizer _tapGestureRecognizer;

    public MaterialCard()
    {
        Padding = 16;
        StrokeThickness = 1;
        StrokeShape = new RoundRectangle { CornerRadius = new CornerRadius(CornerRadius) };
        SetDynamicResource(BackgroundColorProperty, MaterialConstants.Color.Surface);

        _tapGestureRecognizer = new TapGestureRecognizer { Command = new Command(HandleClick) };
        UpdateShadow();
    }

    /// <summary>Raised when a clickable card is tapped.</summary>
    public event EventHandler? Clicked;

    public ICommand? ClickCommand
    {
        get => (ICommand?)GetValue(ClickCommandProperty);
        set => SetValue(ClickCommandProperty, value);
    }

    public object? ClickCommandParameter
    {
        get => GetValue(ClickCommandParameterProperty);
        set => SetValue(ClickCommandParameterProperty, value);
    }

    public double Elevation
    {
        get => (double)GetValue(ElevationProperty);
        set => SetValue(ElevationProperty, value);
    }

    public bool IsClickable
    {
        get => (bool)GetValue(IsClickableProperty);
        set => SetValue(IsClickableProperty, value);
    }

    /// <summary>Compatibility property replacing the Xamarin.Forms Frame corner radius.</summary>
    public float CornerRadius
    {
        get => (float)GetValue(CornerRadiusProperty);
        set => SetValue(CornerRadiusProperty, value);
    }

    /// <summary>Compatibility property replacing the Xamarin.Forms Frame border color.</summary>
    public Color? BorderColor
    {
        get => (Color?)GetValue(BorderColorProperty);
        set => SetValue(BorderColorProperty, value);
    }

    /// <summary>
    /// Compatibility property for Xamarin.Forms Frame. Card shadows are controlled by <see cref="Elevation"/>.
    /// </summary>
    public bool HasShadow
    {
        get => (bool)GetValue(HasShadowProperty);
        set => SetValue(HasShadowProperty, value);
    }

    protected virtual void OnClick()
    {
        Clicked?.Invoke(this, EventArgs.Empty);
        if (ClickCommand?.CanExecute(ClickCommandParameter) == true)
        {
            ClickCommand.Execute(ClickCommandParameter);
        }
    }

    private async void HandleClick()
    {
        if (!IsClickable || !IsEnabled)
        {
            return;
        }

        await this.FadeToAsync(0.86, 60, Easing.CubicOut);
        await this.FadeToAsync(1, 100, Easing.CubicIn);
        OnClick();
    }

    private void UpdateClickability(bool isClickable)
    {
        if (isClickable && !GestureRecognizers.Contains(_tapGestureRecognizer))
        {
            GestureRecognizers.Add(_tapGestureRecognizer);
        }
        else if (!isClickable)
        {
            GestureRecognizers.Remove(_tapGestureRecognizer);
        }
    }

    private void UpdateShadow()
    {
        if (Elevation <= 0)
        {
            ClearValue(ShadowProperty);
            return;
        }

        Shadow = new Shadow
        {
            Brush = Colors.Black,
            Offset = new Point(0, Math.Max(1, Elevation / 2)),
            Radius = (float)Math.Max(1, Elevation * 2),
            Opacity = 0.2f
        };
    }
}
