using System.Runtime.CompilerServices;
using MAUI.Material.Resources;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace MAUI.Material;

/// <summary>A Material Design button with elevated, flat, outlined, and text variants.</summary>
public class MaterialButton : Button, IMaterialButtonControl
{
    public const string MaterialButtonColorChanged = "BackgroundColorChanged";

    private Color? _backgroundBeforeTransientState;

    public static readonly BindableProperty AllCapsProperty = BindableProperty.Create(
        nameof(AllCaps), typeof(bool), typeof(MaterialButton), true,
        propertyChanged: static (bindable, _, value) =>
            ((MaterialButton)bindable).TextTransform = (bool)value ? TextTransform.Uppercase : TextTransform.None);

    public static readonly BindableProperty ButtonTypeProperty = BindableProperty.Create(
        nameof(ButtonType), typeof(MaterialButtonType), typeof(MaterialButton), MaterialButtonType.Elevated,
        propertyChanged: static (bindable, _, value) => ((MaterialButton)bindable).ApplyButtonType((MaterialButtonType)value));

    public static readonly BindableProperty DisabledBackgroundColorProperty = BindableProperty.Create(
        nameof(DisabledBackgroundColor), typeof(Color), typeof(MaterialButton), default(Color));

    public static readonly BindableProperty PressedBackgroundColorProperty = BindableProperty.Create(
        nameof(PressedBackgroundColor), typeof(Color), typeof(MaterialButton), default(Color));

    public static readonly BindableProperty ElevationProperty = BindableProperty.Create(
        nameof(Elevation), typeof(MaterialElevation), typeof(MaterialButton), new MaterialElevation(2, 8),
        propertyChanged: static (bindable, _, _) => ((MaterialButton)bindable).UpdateShadow());

    public MaterialButton()
    {
        SetDynamicResource(FontFamilyProperty, MaterialConstants.FontFamily.Button);
        SetDynamicResource(FontSizeProperty, "Material.FontSize.Button");
        SetDynamicResource(BackgroundColorProperty, MaterialConstants.Color.Secondary);
        SetDynamicResource(TextColorProperty, MaterialConstants.Color.OnSecondary);
        SetDynamicResource(HeightRequestProperty, MaterialConstants.Button.Height);
        SetDynamicResource(CornerRadiusProperty, MaterialConstants.Button.CornerRadius);

        FontAttributes = FontAttributes.Bold;
        CharacterSpacing = 2.25;
        MinimumWidthRequest = 64;
        TextTransform = TextTransform.Uppercase;

        Pressed += OnPressed;
        Released += OnReleased;
        ApplyButtonType(ButtonType);
    }

    public MaterialElevation Elevation
    {
        get => (MaterialElevation)GetValue(ElevationProperty);
        set => SetValue(ElevationProperty, value);
    }

    /// <summary>Gets or sets whether the button text is displayed in uppercase.</summary>
    public bool AllCaps
    {
        get => (bool)GetValue(AllCapsProperty);
        set => SetValue(AllCapsProperty, value);
    }

    public virtual MaterialButtonType ButtonType
    {
        get => (MaterialButtonType)GetValue(ButtonTypeProperty);
        set => SetValue(ButtonTypeProperty, value);
    }

    public Color? DisabledBackgroundColor
    {
        get => (Color?)GetValue(DisabledBackgroundColorProperty);
        set => SetValue(DisabledBackgroundColorProperty, value);
    }

    public Color? PressedBackgroundColor
    {
        get => (Color?)GetValue(PressedBackgroundColorProperty);
        set => SetValue(PressedBackgroundColorProperty, value);
    }

    protected override void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        base.OnPropertyChanged(propertyName);

        if (propertyName == nameof(IsEnabled))
        {
            if (!IsEnabled && DisabledBackgroundColor is { } disabledColor)
            {
                _backgroundBeforeTransientState ??= BackgroundColor;
                BackgroundColor = disabledColor;
            }
            else if (IsEnabled)
            {
                RestoreBackground();
                ApplyButtonType(ButtonType);
            }

            UpdateShadow();
        }
    }

    private void ApplyButtonType(MaterialButtonType type)
    {
        var transparent = type is MaterialButtonType.Outlined or MaterialButtonType.Text;
        if (transparent)
        {
            _backgroundBeforeTransientState ??= BackgroundColor;
            BackgroundColor = Colors.Transparent;
            SetDynamicResource(TextColorProperty, MaterialConstants.Color.Secondary);
        }
        else
        {
            RestoreBackground();
            SetDynamicResource(TextColorProperty, MaterialConstants.Color.OnSecondary);
        }

        if (type == MaterialButtonType.Outlined)
        {
            if (BorderColor is null || BorderColor == Colors.Transparent)
            {
                SetDynamicResource(BorderColorProperty, MaterialConstants.Button.OutlinedBorderColor);
            }

            if (BorderWidth <= 0)
            {
                SetDynamicResource(BorderWidthProperty, MaterialConstants.Button.OutlinedBorderWidth);
            }
        }
        else if (type == MaterialButtonType.Text)
        {
            BorderWidth = 0;
        }

        UpdateShadow();
    }

    private void OnPressed(object? sender, EventArgs e)
    {
        if (PressedBackgroundColor is { } pressedColor)
        {
            _backgroundBeforeTransientState ??= BackgroundColor;
            BackgroundColor = pressedColor;
        }

        UpdateShadow(pressed: true);
    }

    private void OnReleased(object? sender, EventArgs e)
    {
        RestoreBackground();
        ApplyButtonType(ButtonType);
    }

    private void RestoreBackground()
    {
        if (_backgroundBeforeTransientState is not { } background)
        {
            return;
        }

        BackgroundColor = background;
        _backgroundBeforeTransientState = null;
    }

    private void UpdateShadow(bool pressed = false)
    {
        if (ButtonType != MaterialButtonType.Elevated || !IsEnabled)
        {
            ClearValue(ShadowProperty);
            return;
        }

        var elevation = pressed ? Elevation.PressedElevation : Elevation.RestingElevation;
        Shadow = new Shadow
        {
            Brush = Colors.Black,
            Offset = new Point(0, Math.Max(1, elevation / 2)),
            Radius = (float)Math.Max(1, elevation),
            Opacity = 0.24f
        };
    }
}
