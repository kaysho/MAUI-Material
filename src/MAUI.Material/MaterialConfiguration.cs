using Microsoft.Maui.Graphics;

namespace MAUI.Material;

/// <summary>Describes the color and typography overrides for a Material theme.</summary>
public sealed class MaterialConfiguration
{
    public MaterialColorConfiguration? ColorConfiguration { get; set; }
    public MaterialColorConfiguration? LightColorConfiguration { get; set; }
    public MaterialColorConfiguration? DarkColorConfiguration { get; set; }
    public MaterialFontConfiguration? FontConfiguration { get; set; }
    public MaterialSizeConfiguration? SizeConfiguration { get; set; }
    public bool AutoDetectAppTheme { get; set; } = true;

    public MaterialColorConfiguration? Colors
    {
        get => ColorConfiguration ?? LightColorConfiguration;
        set => ColorConfiguration = value;
    }

    public MaterialColorConfiguration? LightColors
    {
        get => LightColorConfiguration ?? ColorConfiguration;
        set => LightColorConfiguration = value;
    }

    public MaterialColorConfiguration? DarkColors
    {
        get => DarkColorConfiguration;
        set => DarkColorConfiguration = value;
    }

    public MaterialFontConfiguration? Fonts
    {
        get => FontConfiguration;
        set => FontConfiguration = value;
    }

    public MaterialSizeConfiguration? Sizes
    {
        get => SizeConfiguration;
        set => SizeConfiguration = value;
    }

    /// <summary>Creates a default Light theme configuration.</summary>
    public static MaterialConfiguration DefaultLight => new()
    {
        ColorConfiguration = MaterialColorConfiguration.DefaultLight
    };

    /// <summary>Creates a default Dark theme configuration.</summary>
    public static MaterialConfiguration DefaultDark => new()
    {
        ColorConfiguration = MaterialColorConfiguration.DefaultDark
    };
}

/// <summary>Material 2 color roles. Defaults match the standard Material theme.</summary>
public sealed class MaterialColorConfiguration
{
    public Color Primary { get; set; } = Color.FromArgb("#6200EE");
    public Color PrimaryVariant { get; set; } = Color.FromArgb("#3700B3");
    public Color? Secondary { get; set; }
    public Color SecondaryVariant { get; set; } = Color.FromArgb("#018786");
    public Color OnPrimary { get; set; } = Colors.White;
    public Color? OnSecondary { get; set; }
    public Color Background { get; set; } = Color.FromArgb("#EAEAEA");
    public Color Surface { get; set; } = Colors.White;
    public Color Error { get; set; } = Color.FromArgb("#B00020");
    public Color OnBackground { get; set; } = Colors.Black;
    public Color OnSurface { get; set; } = Colors.Black;
    public Color OnError { get; set; } = Colors.White;

    internal Color EffectiveSecondary => Secondary ?? Primary;
    internal Color EffectiveOnSecondary => OnSecondary ?? OnPrimary;

    /// <summary>Creates a default Light theme color palette.</summary>
    public static MaterialColorConfiguration DefaultLight => new()
    {
        Primary = Color.FromArgb("#6200EE"),
        PrimaryVariant = Color.FromArgb("#3700B3"),
        Secondary = Color.FromArgb("#03DAC6"),
        SecondaryVariant = Color.FromArgb("#018786"),
        Background = Color.FromArgb("#EAEAEA"),
        Surface = Colors.White,
        Error = Color.FromArgb("#B00020"),
        OnPrimary = Colors.White,
        OnSecondary = Colors.Black,
        OnBackground = Colors.Black,
        OnSurface = Colors.Black,
        OnError = Colors.White
    };

    /// <summary>Creates a default Dark theme color palette following Material Design specifications.</summary>
    public static MaterialColorConfiguration DefaultDark => new()
    {
        Primary = Color.FromArgb("#BB86FC"),
        PrimaryVariant = Color.FromArgb("#3700B3"),
        Secondary = Color.FromArgb("#03DAC6"),
        SecondaryVariant = Color.FromArgb("#03DAC6"),
        Background = Color.FromArgb("#121212"),
        Surface = Color.FromArgb("#1E1E1E"),
        Error = Color.FromArgb("#CF6679"),
        OnPrimary = Colors.Black,
        OnSecondary = Colors.Black,
        OnBackground = Colors.White,
        OnSurface = Colors.White,
        OnError = Colors.Black
    };
}

/// <summary>Font-family aliases for each Material type scale.</summary>
/// <remarks>Font files and aliases are registered by the consuming app in MauiProgram.</remarks>
public sealed class MaterialFontConfiguration
{
    public string? H1 { get; set; }
    public string? H2 { get; set; }
    public string? H3 { get; set; }
    public string? H4 { get; set; }
    public string? H5 { get; set; }
    public string? H6 { get; set; }
    public string? Subtitle1 { get; set; }
    public string? Subtitle2 { get; set; }
    public string? Body1 { get; set; }
    public string? Body2 { get; set; }
    public string? Button { get; set; }
    public string? Caption { get; set; }
    public string? Overline { get; set; }
}
