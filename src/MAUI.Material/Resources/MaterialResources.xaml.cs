namespace MAUI.Material.Resources;

/// <summary>Aggregates all phase-one Material colors, typography tokens, and styles.</summary>
public partial class MaterialResources : ResourceDictionary
{
    public MaterialResources()
        : this(null)
    {
    }

    internal MaterialResources(MaterialConfiguration? configuration)
    {
        InitializeComponent();
        if (configuration != null)
        {
            Apply(configuration);
        }
        else
        {
            var isDark = Application.Current?.RequestedTheme == AppTheme.Dark;
            ApplyColors(isDark ? MaterialColorConfiguration.DefaultDark : MaterialColorConfiguration.DefaultLight);
        }
    }

    public void ApplyColors(MaterialColorConfiguration colors)
    {
        ArgumentNullException.ThrowIfNull(colors);

        this[MaterialConstants.Color.Primary] = colors.Primary;
        this[MaterialConstants.Color.PrimaryVariant] = colors.PrimaryVariant;
        this[MaterialConstants.Color.Secondary] = colors.EffectiveSecondary;
        this[MaterialConstants.Color.SecondaryVariant] = colors.SecondaryVariant;
        this[MaterialConstants.Color.OnPrimary] = colors.OnPrimary;
        this[MaterialConstants.Color.OnSecondary] = colors.EffectiveOnSecondary;
        this[MaterialConstants.Color.Background] = colors.Background;
        this[MaterialConstants.Color.Surface] = colors.Surface;
        this[MaterialConstants.Color.Error] = colors.Error;
        this[MaterialConstants.Color.OnBackground] = colors.OnBackground;
        this[MaterialConstants.Color.OnSurface] = colors.OnSurface;
        this[MaterialConstants.Color.OnError] = colors.OnError;
    }

    public void Apply(MaterialConfiguration? configuration)
    {
        if (configuration?.Colors is { } colors)
        {
            ApplyColors(colors);
        }

        if (configuration?.Fonts is { } fonts)
        {
            SetFont(MaterialConstants.FontFamily.H1, fonts.H1);
            SetFont(MaterialConstants.FontFamily.H2, fonts.H2);
            SetFont(MaterialConstants.FontFamily.H3, fonts.H3);
            SetFont(MaterialConstants.FontFamily.H4, fonts.H4);
            SetFont(MaterialConstants.FontFamily.H5, fonts.H5);
            SetFont(MaterialConstants.FontFamily.H6, fonts.H6);
            SetFont(MaterialConstants.FontFamily.Subtitle1, fonts.Subtitle1);
            SetFont(MaterialConstants.FontFamily.Subtitle2, fonts.Subtitle2);
            SetFont(MaterialConstants.FontFamily.Body1, fonts.Body1);
            SetFont(MaterialConstants.FontFamily.Body2, fonts.Body2);
            SetFont(MaterialConstants.FontFamily.Button, fonts.Button);
            SetFont(MaterialConstants.FontFamily.Caption, fonts.Caption);
            SetFont(MaterialConstants.FontFamily.Overline, fonts.Overline);
        }

        if (configuration?.Sizes is { } sizes)
        {
            this[MaterialConstants.Button.Height] = sizes.ButtonHeight;
            this[MaterialConstants.Button.CornerRadius] = sizes.ButtonCornerRadius;
            this[MaterialConstants.Button.OutlinedBorderWidth] = sizes.OutlinedButtonBorderWidth;
            this[MaterialConstants.Size.SliderHeight] = sizes.SliderHeight;
            this[MaterialConstants.Size.LineHeight] = sizes.LineHeight;
            this[MaterialConstants.Size.DialogMargin] = sizes.DialogMargin;
            this[MaterialConstants.Size.SnackbarMargin] = sizes.SnackbarMargin;
        }
    }

    private void SetFont(string key, string? fontFamily)
    {
        if (!string.IsNullOrWhiteSpace(fontFamily))
        {
            this[key] = fontFamily;
        }
    }
}
