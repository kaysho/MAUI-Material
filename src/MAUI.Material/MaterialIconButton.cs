using System.Windows.Input;
using MAUI.Material.Resources;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace MAUI.Material;

/// <summary>A Material button whose content is a tintable image.</summary>
public class MaterialIconButton : ContentView, IMaterialButtonControl, IMaterialTintableControl
{
    public static readonly new BindableProperty BackgroundColorProperty = Forward<Color?>(nameof(BackgroundColor), null);
    public static readonly BindableProperty BorderColorProperty = Forward<Color?>(nameof(BorderColor), null);
    public static readonly BindableProperty BorderWidthProperty = Forward(nameof(BorderWidth), 0d);
    public static readonly BindableProperty ButtonTypeProperty = Forward(nameof(ButtonType), MaterialButtonType.Elevated);
    public static readonly BindableProperty CommandParameterProperty = Forward<object?>(nameof(CommandParameter), null);
    public static readonly BindableProperty CommandProperty = Forward<ICommand?>(nameof(Command), null);
    public static readonly BindableProperty CornerRadiusProperty = Forward(nameof(CornerRadius), 4);
    public static readonly BindableProperty DisabledBackgroundColorProperty = Forward<Color?>(nameof(DisabledBackgroundColor), null);
    public static readonly BindableProperty ElevationProperty = Forward(nameof(Elevation), new MaterialElevation(2, 8));
    public static readonly BindableProperty ImageProperty = Forward<ImageSource?>(nameof(Image), null);
    public static readonly BindableProperty PressedBackgroundColorProperty = Forward<Color?>(nameof(PressedBackgroundColor), null);
    public static readonly BindableProperty TintColorProperty = Forward<Color?>(nameof(TintColor), null);

    private readonly MaterialButton _button;
    private readonly MaterialIcon _icon;

    public MaterialIconButton()
    {
        _button = new MaterialButton
        {
            Text = null,
            Padding = 0,
            MinimumWidthRequest = 0,
            MinimumHeightRequest = 0,
            HorizontalOptions = LayoutOptions.Fill,
            VerticalOptions = LayoutOptions.Fill
        };
        _icon = new MaterialIcon
        {
            WidthRequest = 24,
            HeightRequest = 24,
            HorizontalOptions = LayoutOptions.Center,
            VerticalOptions = LayoutOptions.Center,
            InputTransparent = true
        };
        Content = new Grid
        {
            BackgroundColor = Colors.Transparent,
            Children = { _button, _icon }
        };
        base.BackgroundColor = Colors.Transparent;
        SetDynamicResource(WidthRequestProperty, MaterialConstants.Button.Height);
        SetDynamicResource(HeightRequestProperty, MaterialConstants.Button.Height);
        _button.Clicked += (_, _) => OnButtonClicked(true);
        Refresh();
    }

    public event EventHandler? Clicked;

    public new Color? BackgroundColor { get => Get<Color?>(BackgroundColorProperty); set => SetValue(BackgroundColorProperty, value); }
    Color IMaterialButtonControl.BackgroundColor { get => BackgroundColor ?? Colors.Transparent; set => BackgroundColor = value; }
    public Color? BorderColor { get => Get<Color?>(BorderColorProperty); set => SetValue(BorderColorProperty, value); }
    public double BorderWidth { get => Get<double>(BorderWidthProperty); set => SetValue(BorderWidthProperty, value); }
    public MaterialButtonType ButtonType { get => Get<MaterialButtonType>(ButtonTypeProperty); set => SetValue(ButtonTypeProperty, value); }
    public ICommand? Command { get => Get<ICommand?>(CommandProperty); set => SetValue(CommandProperty, value); }
    public object? CommandParameter { get => Get<object?>(CommandParameterProperty); set => SetValue(CommandParameterProperty, value); }
    public int CornerRadius { get => Get<int>(CornerRadiusProperty); set => SetValue(CornerRadiusProperty, value); }
    public Color? DisabledBackgroundColor { get => Get<Color?>(DisabledBackgroundColorProperty); set => SetValue(DisabledBackgroundColorProperty, value); }
    public MaterialElevation Elevation { get => Get<MaterialElevation>(ElevationProperty); set => SetValue(ElevationProperty, value); }
    public ImageSource? Image { get => Get<ImageSource?>(ImageProperty); set => SetValue(ImageProperty, value); }
    public ICommand? InternalCommand { get; set; }
    public Color? PressedBackgroundColor { get => Get<Color?>(PressedBackgroundColorProperty); set => SetValue(PressedBackgroundColorProperty, value); }
    public Color? TintColor { get => Get<Color?>(TintColorProperty); set => SetValue(TintColorProperty, value); }

    protected virtual void OnButtonClicked(bool handled)
    {
        Clicked?.Invoke(this, EventArgs.Empty);
        InternalCommand?.Execute(null);
        if (handled && Command?.CanExecute(CommandParameter) == true)
        {
            Command.Execute(CommandParameter);
        }
    }

    protected override void OnPropertyChanged(string? propertyName = null)
    {
        base.OnPropertyChanged(propertyName);
        if (_button is not null)
        {
            Refresh();
        }
    }

    private static BindableProperty Forward<T>(string name, T value) =>
        BindableProperty.Create(name, typeof(T), typeof(MaterialIconButton), value);

    private T Get<T>(BindableProperty property) => (T)GetValue(property);

    private void Refresh()
    {
        _button.ButtonType = ButtonType;
        if (ButtonType is MaterialButtonType.Outlined or MaterialButtonType.Text)
        {
            _button.BackgroundColor = Colors.Transparent;
        }
        else if (BackgroundColor is { } bg && bg != Colors.Transparent)
        {
            _button.BackgroundColor = bg;
        }
        else
        {
            _button.SetDynamicResource(VisualElement.BackgroundColorProperty, MaterialConstants.Color.Secondary);
        }

        _button.BorderColor = BorderColor;
        _button.BorderWidth = BorderWidth;
        _button.CornerRadius = CornerRadius;
        _button.DisabledBackgroundColor = DisabledBackgroundColor;
        _button.PressedBackgroundColor = PressedBackgroundColor;
        _button.Elevation = Elevation;
        _button.IsEnabled = IsEnabled;
        if (WidthRequest > 0) _button.WidthRequest = WidthRequest;
        if (HeightRequest > 0) _button.HeightRequest = HeightRequest;
        _icon.Source = Image;

        if (TintColor is { } tint)
        {
            _icon.TintColor = tint;
        }
        else
        {
            _icon.SetDynamicResource(MaterialIcon.TintColorProperty,
                ButtonType is MaterialButtonType.Outlined or MaterialButtonType.Text
                    ? MaterialConstants.Color.Secondary
                    : MaterialConstants.Color.OnSecondary);
        }
    }
}
