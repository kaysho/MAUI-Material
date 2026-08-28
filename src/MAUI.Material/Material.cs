using MAUI.Material.Resources;
using Microsoft.Maui.Controls;

namespace MAUI.Material;

/// <summary>Provides access to the Material resources used by the current application.</summary>
public static class Material
{
    private static MaterialColorConfiguration _lightColors = MaterialColorConfiguration.DefaultLight;
    private static MaterialColorConfiguration _darkColors = MaterialColorConfiguration.DefaultDark;
    private static MaterialFontConfiguration? _fonts;
    private static MaterialSizeConfiguration? _sizes;
    private static AppTheme _currentTheme = AppTheme.Unspecified;
    private static bool _trackingSubscribed;

    /// <summary>Gets the currently active theme setting (Light, Dark, or Unspecified for system auto).</summary>
    public static AppTheme CurrentTheme => _currentTheme;

    /// <summary>Compatibility entry point matching XF.Material.</summary>
    public static void Init(Application application, MaterialConfiguration? configuration = null) =>
        Initialize(application, configuration);

    /// <summary>Adds the Material resource dictionaries and optionally applies Light and Dark theme configurations.</summary>
    public static void Initialize(
        Application application,
        MaterialConfiguration? configuration = null,
        MaterialConfiguration? darkConfiguration = null,
        bool enableAutoThemeTracking = true)
    {
        ArgumentNullException.ThrowIfNull(application);

        if (configuration?.LightColorConfiguration != null)
            _lightColors = configuration.LightColorConfiguration;
        else if (configuration?.ColorConfiguration != null)
            _lightColors = configuration.ColorConfiguration;
        else
            _lightColors = MaterialColorConfiguration.DefaultLight;

        if (darkConfiguration?.DarkColorConfiguration != null)
            _darkColors = darkConfiguration.DarkColorConfiguration;
        else if (darkConfiguration?.ColorConfiguration != null)
            _darkColors = darkConfiguration.ColorConfiguration;
        else if (configuration?.DarkColorConfiguration != null)
            _darkColors = configuration.DarkColorConfiguration;
        else
            _darkColors = MaterialColorConfiguration.DefaultDark;

        _fonts = configuration?.Fonts ?? darkConfiguration?.Fonts;
        _sizes = configuration?.Sizes ?? darkConfiguration?.Sizes;

        var initialTheme = application.RequestedTheme;
        _currentTheme = AppTheme.Unspecified;

        var activeColors = (initialTheme == AppTheme.Dark) ? _darkColors : _lightColors;
        var activeConfig = new MaterialConfiguration
        {
            Colors = activeColors,
            Fonts = _fonts,
            Sizes = _sizes
        };

        var dictionaries = application.Resources.MergedDictionaries;
        foreach (var dictionary in dictionaries.OfType<MaterialResources>().ToArray())
        {
            dictionaries.Remove(dictionary);
        }

        dictionaries.Add(new MaterialResources(activeConfig));

        if (enableAutoThemeTracking && (configuration?.AutoDetectAppTheme ?? true))
        {
            EnableThemeTracking(application);
        }
    }

    /// <summary>Manually sets the application theme to Light, Dark, or Unspecified (automatic system mode).</summary>
    public static void SetTheme(AppTheme theme)
    {
        var application = Application.Current
            ?? throw new InvalidOperationException("A MAUI Application must exist before a Material theme can be applied.");

        _currentTheme = theme;

        var effectiveTheme = theme == AppTheme.Unspecified
            ? application.RequestedTheme
            : theme;

        var activeColors = (effectiveTheme == AppTheme.Dark) ? _darkColors : _lightColors;
        ApplyColorsToApplication(application, activeColors);
    }

    /// <summary>Subscribes to system theme changes to automatically update colors.</summary>
    public static void EnableThemeTracking(Application application)
    {
        ArgumentNullException.ThrowIfNull(application);

        if (!_trackingSubscribed)
        {
            application.RequestedThemeChanged += OnRequestedThemeChanged;
            _trackingSubscribed = true;
        }
    }

    /// <summary>Unsubscribes from system theme changes.</summary>
    public static void DisableThemeTracking(Application application)
    {
        ArgumentNullException.ThrowIfNull(application);

        if (_trackingSubscribed)
        {
            application.RequestedThemeChanged -= OnRequestedThemeChanged;
            _trackingSubscribed = false;
        }
    }

    private static void OnRequestedThemeChanged(object? sender, AppThemeChangedEventArgs e)
    {
        if (_currentTheme == AppTheme.Unspecified)
        {
            if (Application.Current is { } app)
            {
                var activeColors = (e.RequestedTheme == AppTheme.Dark) ? _darkColors : _lightColors;
                ApplyColorsToApplication(app, activeColors);
            }
        }
    }

    private static void ApplyColorsToApplication(Application application, MaterialColorConfiguration colors)
    {
        foreach (var dictionary in application.Resources.MergedDictionaries.OfType<MaterialResources>())
        {
            dictionary.ApplyColors(colors);
        }
    }

    /// <summary>Applies a configuration stored in the application's resources.</summary>
    public static void Use(string resourceKey)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(resourceKey);

        var application = Application.Current
            ?? throw new InvalidOperationException("A MAUI Application must exist before a Material theme can be applied.");
        var configuration = GetResource<MaterialConfiguration>(resourceKey)
            ?? throw new KeyNotFoundException($"No MaterialConfiguration was found with the key '{resourceKey}'.");

        Initialize(application, configuration);
    }

    /// <summary>Gets a resource from the current application's resource dictionary.</summary>
    public static T? GetResource<T>(string resourceKey)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(resourceKey);

        var resources = Application.Current?.Resources
            ?? throw new InvalidOperationException("Material resources are only available after the MAUI Application has been created.");

        if (!resources.TryGetValue(resourceKey, out var value))
        {
            return default;
        }

        return value is T resource
            ? resource
            : throw new InvalidCastException(
                $"The resource '{resourceKey}' is {value?.GetType().FullName ?? "null"}, not {typeof(T).FullName}.");
    }

    /// <summary>Provides strongly typed access to the current Material color resources.</summary>
    public static class Color
    {
        public static Microsoft.Maui.Graphics.Color Primary => GetRequired<Microsoft.Maui.Graphics.Color>(MaterialConstants.Color.Primary);
        public static Microsoft.Maui.Graphics.Color PrimaryVariant => GetRequired<Microsoft.Maui.Graphics.Color>(MaterialConstants.Color.PrimaryVariant);
        public static Microsoft.Maui.Graphics.Color Secondary => GetRequired<Microsoft.Maui.Graphics.Color>(MaterialConstants.Color.Secondary);
        public static Microsoft.Maui.Graphics.Color SecondaryVariant => GetRequired<Microsoft.Maui.Graphics.Color>(MaterialConstants.Color.SecondaryVariant);
        public static Microsoft.Maui.Graphics.Color OnPrimary => GetRequired<Microsoft.Maui.Graphics.Color>(MaterialConstants.Color.OnPrimary);
        public static Microsoft.Maui.Graphics.Color OnSecondary => GetRequired<Microsoft.Maui.Graphics.Color>(MaterialConstants.Color.OnSecondary);
        public static Microsoft.Maui.Graphics.Color Background => GetRequired<Microsoft.Maui.Graphics.Color>(MaterialConstants.Color.Background);
        public static Microsoft.Maui.Graphics.Color Surface => GetRequired<Microsoft.Maui.Graphics.Color>(MaterialConstants.Color.Surface);
        public static Microsoft.Maui.Graphics.Color Error => GetRequired<Microsoft.Maui.Graphics.Color>(MaterialConstants.Color.Error);
        public static Microsoft.Maui.Graphics.Color OnBackground => GetRequired<Microsoft.Maui.Graphics.Color>(MaterialConstants.Color.OnBackground);
        public static Microsoft.Maui.Graphics.Color OnSurface => GetRequired<Microsoft.Maui.Graphics.Color>(MaterialConstants.Color.OnSurface);
        public static Microsoft.Maui.Graphics.Color OnError => GetRequired<Microsoft.Maui.Graphics.Color>(MaterialConstants.Color.OnError);
    }

    /// <summary>Provides strongly typed access to the current Material font-family aliases.</summary>
    public static class FontFamily
    {
        public static string H1 => GetRequired<string>(MaterialConstants.FontFamily.H1);
        public static string H2 => GetRequired<string>(MaterialConstants.FontFamily.H2);
        public static string H3 => GetRequired<string>(MaterialConstants.FontFamily.H3);
        public static string H4 => GetRequired<string>(MaterialConstants.FontFamily.H4);
        public static string H5 => GetRequired<string>(MaterialConstants.FontFamily.H5);
        public static string H6 => GetRequired<string>(MaterialConstants.FontFamily.H6);
        public static string Subtitle1 => GetRequired<string>(MaterialConstants.FontFamily.Subtitle1);
        public static string Subtitle2 => GetRequired<string>(MaterialConstants.FontFamily.Subtitle2);
        public static string Body1 => GetRequired<string>(MaterialConstants.FontFamily.Body1);
        public static string Body2 => GetRequired<string>(MaterialConstants.FontFamily.Body2);
        public static string Button => GetRequired<string>(MaterialConstants.FontFamily.Button);
        public static string Caption => GetRequired<string>(MaterialConstants.FontFamily.Caption);
        public static string Overline => GetRequired<string>(MaterialConstants.FontFamily.Overline);
    }

    /// <summary>Provides strongly typed access to common component size tokens.</summary>
    public static class Size
    {
        public static double ButtonHeight => GetValue<double>(MaterialConstants.Button.Height);
        public static int ButtonCornerRadius => GetValue<int>(MaterialConstants.Button.CornerRadius);
        public static double OutlinedButtonBorderWidth => GetValue<double>(MaterialConstants.Button.OutlinedBorderWidth);
        public static double SliderHeight => GetValue<double>(MaterialConstants.Size.SliderHeight);
        public static double LineHeight => GetValue<double>(MaterialConstants.Size.LineHeight);
        public static Thickness DialogMargin => GetValue<Thickness>(MaterialConstants.Size.DialogMargin);
        public static Thickness SnackbarMargin => GetValue<Thickness>(MaterialConstants.Size.SnackbarMargin);
    }

    private static T GetRequired<T>(string resourceKey)
        where T : class =>
        GetResource<T>(resourceKey)
        ?? throw new KeyNotFoundException(
            $"The Material resource '{resourceKey}' is unavailable. Merge MaterialResources into App.xaml first.");

    private static T GetValue<T>(string resourceKey)
    {
        var value = GetResource<object>(resourceKey)
            ?? throw new KeyNotFoundException($"The Material resource '{resourceKey}' is unavailable. Merge MaterialResources into App.xaml first.");
        return value is T result
            ? result
            : throw new InvalidCastException($"The Material resource '{resourceKey}' is not a {typeof(T).Name}.");
    }
}
