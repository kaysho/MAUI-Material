using System.Runtime.CompilerServices;
using Microsoft.Maui.Controls;

namespace MAUI.Material;

/// <summary>A label that can apply a Material Design typography role.</summary>
public class MaterialLabel : Label
{
    public const string MaterialLineHeightPropertyName = "MaterialLineHeight";

    /// <summary>Compatibility alias for the Xamarin.Forms control.</summary>
    public static readonly BindableProperty LetterSpacingProperty = CharacterSpacingProperty;

    public static readonly BindableProperty TypeScaleProperty = BindableProperty.Create(
        nameof(TypeScale), typeof(MaterialTypeScale), typeof(MaterialLabel), MaterialTypeScale.None);

    private bool _fontFamilyChanged;
    private bool _fontSizeChanged;
    private bool _letterSpacingChanged;
    private bool _fontAttributesChanged;
    private bool _applyingTypeScale;

    public MaterialLabel() => SetDynamicResource(LineHeightProperty, "Material.LineHeight");

    /// <summary>Gets or sets the spacing between characters.</summary>
    public double LetterSpacing
    {
        get => CharacterSpacing;
        set => CharacterSpacing = value;
    }

    /// <summary>Gets or sets the Material typography role used by this label.</summary>
    public MaterialTypeScale TypeScale
    {
        get => (MaterialTypeScale)GetValue(TypeScaleProperty);
        set => SetValue(TypeScaleProperty, value);
    }

    protected override void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        base.OnPropertyChanged(propertyName);

        if (propertyName == nameof(TypeScale))
        {
            OnTypeScaleChanged(TypeScale);
            return;
        }

        if (_applyingTypeScale)
        {
            return;
        }

        switch (propertyName)
        {
            case nameof(FontSize):
                _fontSizeChanged = true;
                break;
            case nameof(FontFamily):
                _fontFamilyChanged = true;
                break;
            case nameof(CharacterSpacing):
            case nameof(LetterSpacing):
                _letterSpacingChanged = true;
                break;
            case nameof(FontAttributes):
                _fontAttributesChanged = true;
                break;
        }
    }

    protected virtual void OnTypeScaleChanged(MaterialTypeScale typeScale)
    {
        if (typeScale == MaterialTypeScale.None)
        {
            return;
        }

        _applyingTypeScale = true;
        try
        {
            if (!_letterSpacingChanged)
            {
                SetDynamicResource(CharacterSpacingProperty, $"Material.LetterSpacing.{typeScale}");
            }

            if (!_fontFamilyChanged)
            {
                SetDynamicResource(FontFamilyProperty, $"Material.FontFamily.{typeScale}");
            }

            if (!_fontSizeChanged)
            {
                SetDynamicResource(FontSizeProperty, $"Material.FontSize.{typeScale}");
            }

            if (!_fontAttributesChanged)
            {
                FontAttributes = typeScale is MaterialTypeScale.H6 or MaterialTypeScale.Subtitle2 or MaterialTypeScale.Button
                    ? FontAttributes.Bold
                    : FontAttributes.None;
            }
        }
        finally
        {
            _applyingTypeScale = false;
        }
    }
}
