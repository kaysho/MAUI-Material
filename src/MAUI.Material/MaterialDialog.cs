using MAUI.Material.Resources;
using Microsoft.Maui.Controls;
using SkiaSharp.Extended.UI.Controls;

namespace MAUI.Material;

/// <summary>Shows Material-styled alerts, selections, inputs, loading surfaces, and snackbars.</summary>
public sealed class MaterialDialog : IMaterialDialog
{
    private static readonly Lazy<IMaterialDialog> LazyInstance = new(() => new MaterialDialog());
    private MaterialAlertDialogConfiguration? _alertConfiguration;
    private MaterialLoadingDialogConfiguration? _loadingConfiguration;
    private MaterialSnackbarConfiguration? _snackbarConfiguration;
    private MaterialSimpleDialogConfiguration? _simpleConfiguration;
    private MaterialConfirmationDialogConfiguration? _confirmationConfiguration;
    private MaterialInputDialogConfiguration? _inputConfiguration;
    private MaterialAlertDialogConfiguration? _customConfiguration;

    private MaterialDialog() { }

    public static IMaterialDialog Instance => LazyInstance.Value;

    public Task AlertAsync(string message, MaterialAlertDialogConfiguration? configuration = null) =>
        AlertAsync(message, null, "Ok", configuration);

    public Task AlertAsync(string message, string? title, MaterialAlertDialogConfiguration? configuration = null) =>
        AlertAsync(message, title, "Ok", configuration);

    public async Task AlertAsync(string message, string? title, string acknowledgementText, MaterialAlertDialogConfiguration? configuration = null)
    {
        var config = configuration ?? _alertConfiguration ?? new MaterialAlertDialogConfiguration();
        var host = new MaterialModalHost<bool>(title, message, null, [(acknowledgementText, () => true, true)], config);
        await host.ShowAsync();
        await host.Result;
    }

    public async Task<bool?> ConfirmAsync(string message, string? title = null, string confirmingText = "Ok", string dismissiveText = "Cancel", MaterialAlertDialogConfiguration? configuration = null)
    {
        var config = configuration ?? _alertConfiguration ?? new MaterialAlertDialogConfiguration();
        var host = new MaterialModalHost<bool?>(title, message, null,
            [(dismissiveText, () => false, false), (confirmingText, () => true, true)], config);
        await host.ShowAsync();
        return await host.Result;
    }

    public async Task<string> InputAsync(string? title = null, string? message = null, string? inputText = null, string inputPlaceholder = "Enter input", string confirmingText = "Ok", string dismissiveText = "Cancel", MaterialInputDialogConfiguration? configuration = null)
    {
        var config = configuration ?? _inputConfiguration ?? new MaterialInputDialogConfiguration();
        var field = new MaterialTextField
        {
            Text = inputText ?? string.Empty,
            Placeholder = inputPlaceholder,
            InputType = config.InputType,
            MaxLength = config.InputMaxLength
        };
        if (config.InputPlaceholderColor is not null) field.PlaceholderColor = config.InputPlaceholderColor;
        if (config.InputTextColor is not null) field.TextColor = config.InputTextColor;
        if (config.InputTextFontFamily is not null) field.TextFontFamily = config.InputTextFontFamily;
        if (config.InputPlaceholderFontFamily is not null) field.PlaceholderFontFamily = config.InputPlaceholderFontFamily;

        var host = new MaterialModalHost<string>(title, message, field,
            [(dismissiveText, () => string.Empty, false), (confirmingText, () => field.Text, true)], config);
        await host.ShowAsync();
        return await host.Result;
    }

    public async Task<IMaterialModalPage> LoadingDialogAsync(string message, MaterialLoadingDialogConfiguration? configuration = null)
    {
        var config = configuration ?? _loadingConfiguration ?? new MaterialLoadingDialogConfiguration();
        var indicator = new ActivityIndicator { IsRunning = true, HorizontalOptions = LayoutOptions.Center };
        if (config.TintColor is not null)
        {
            indicator.Color = config.TintColor;
        }
        else
        {
            indicator.SetDynamicResource(ActivityIndicator.ColorProperty, MaterialConstants.Color.Primary);
        }
        var host = new MaterialModalHost<bool>(null, message, indicator, [], config);
        await host.ShowAsync();
        return host;
    }

    public async Task<IMaterialModalPage> LoadingDialogAsync(string message, string lottieAnimation, MaterialLoadingDialogConfiguration? configuration = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(lottieAnimation);
        var config = configuration ?? _loadingConfiguration ?? new MaterialLoadingDialogConfiguration();
        var animation = new SKLottieView
        {
            Source = new SKFileLottieImageSource { File = lottieAnimation },
            RepeatCount = -1,
            IsAnimationEnabled = true,
            WidthRequest = 96,
            HeightRequest = 96,
            HorizontalOptions = LayoutOptions.Center
        };
        var host = new MaterialModalHost<bool>(null, message, animation, [], config);
        await host.ShowAsync();
        return host;
    }

    public Task<IMaterialModalPage> LoadingSnackbarAsync(string message, MaterialSnackbarConfiguration? configuration = null) =>
        MaterialSnackbar.ShowLoadingAsync(message, configuration ?? _snackbarConfiguration);

    public Task<int> SelectActionAsync(IList<string> actions, MaterialSimpleDialogConfiguration? configuration = null) =>
        SelectActionAsync(null, actions, configuration);

    public async Task<int> SelectActionAsync(string? title, IList<string> actions, MaterialSimpleDialogConfiguration? configuration = null)
    {
        ArgumentNullException.ThrowIfNull(actions);
        var config = configuration ?? _simpleConfiguration ?? new MaterialSimpleDialogConfiguration();
        var actionButtons = actions.Select((action, index) => (action, (Func<int>)(() => index), true));
        var host = new MaterialModalHost<int>(title, null, null, actionButtons, config);
        await host.ShowAsync();
        return await host.Result;
    }

    public Task<int> SelectChoiceAsync(string title, IList<string> choices, string confirmingText = "Ok", string dismissiveText = "Cancel", MaterialConfirmationDialogConfiguration? configuration = null, bool closeOnSelection = false) =>
        SelectChoiceAsync(title, choices, -1, confirmingText, dismissiveText, configuration, closeOnSelection);

    public async Task<int> SelectChoiceAsync(string title, IList<string> choices, int selectedIndex, string confirmingText = "Ok", string dismissiveText = "Cancel", MaterialConfirmationDialogConfiguration? configuration = null, bool closeOnSelection = false)
    {
        ValidateChoices(title, choices);
        var config = configuration ?? _confirmationConfiguration ?? new MaterialConfirmationDialogConfiguration();
        var group = new MaterialRadioButtonGroup(choices)
        {
            SelectedIndex = selectedIndex
        };
        if (config.ControlSelectedColor is not null)
        {
            group.SelectedColor = config.ControlSelectedColor;
        }
        else
        {
            group.SetDynamicResource(MaterialRadioButtonGroup.SelectedColorProperty, MaterialConstants.Color.Primary);
        }
        if (config.ControlUnselectedColor is not null)
        {
            group.UnselectedColor = config.ControlUnselectedColor;
        }
        else
        {
            group.SetDynamicResource(MaterialRadioButtonGroup.UnselectedColorProperty, MaterialConstants.Color.OnSurface);
        }
        if (config.TextColor is not null)
        {
            group.TextColor = config.TextColor;
        }
        else
        {
            group.SetDynamicResource(MaterialRadioButtonGroup.TextColorProperty, MaterialConstants.Color.OnSurface);
        }

        var actions = closeOnSelection
            ? Array.Empty<(string, Func<int>, bool)>()
            : [(dismissiveText, (Func<int>)(() => -1), false), (confirmingText, (Func<int>)(() => group.SelectedIndex), true)];
        var host = new MaterialModalHost<int>(title, null, group, actions, config);
        if (closeOnSelection)
        {
            group.SelectedIndexChanged += async (_, args) => await host.CloseAsync(args.Index);
        }
        await host.ShowAsync();
        return await host.Result;
    }

    public Task<int[]> SelectChoicesAsync(string title, IList<string> choices, string confirmingText = "Ok", string dismissiveText = "Cancel", MaterialConfirmationDialogConfiguration? configuration = null) =>
        SelectChoicesAsync(title, choices, [], confirmingText, dismissiveText, configuration);

    public async Task<int[]> SelectChoicesAsync(string title, IList<string> choices, IList<int> selectedIndices, string confirmingText = "Ok", string dismissiveText = "Cancel", MaterialConfirmationDialogConfiguration? configuration = null)
    {
        ValidateChoices(title, choices);
        var config = configuration ?? _confirmationConfiguration ?? new MaterialConfirmationDialogConfiguration();
        var group = new MaterialCheckboxGroup(choices)
        {
            SelectedIndices = selectedIndices.ToList()
        };
        if (config.ControlSelectedColor is not null)
        {
            group.SelectedColor = config.ControlSelectedColor;
        }
        else
        {
            group.SetDynamicResource(MaterialCheckboxGroup.SelectedColorProperty, MaterialConstants.Color.Primary);
        }
        if (config.ControlUnselectedColor is not null)
        {
            group.UnselectedColor = config.ControlUnselectedColor;
        }
        else
        {
            group.SetDynamicResource(MaterialCheckboxGroup.UnselectedColorProperty, MaterialConstants.Color.OnSurface);
        }
        if (config.TextColor is not null)
        {
            group.TextColor = config.TextColor;
        }
        else
        {
            group.SetDynamicResource(MaterialCheckboxGroup.TextColorProperty, MaterialConstants.Color.OnSurface);
        }

        var host = new MaterialModalHost<int[]>(title, null, group,
            [(dismissiveText, () => [], false), (confirmingText, () => group.SelectedIndices.ToArray(), true)], config);
        await host.ShowAsync();
        return await host.Result;
    }

    public void SetGlobalStyles(MaterialAlertDialogConfiguration? dialogConfiguration = null, MaterialLoadingDialogConfiguration? loadingDialogConfiguration = null, MaterialSnackbarConfiguration? snackbarConfiguration = null, MaterialSimpleDialogConfiguration? simpleDialogConfiguration = null, MaterialConfirmationDialogConfiguration? confirmationDialogConfiguration = null, MaterialInputDialogConfiguration? inputDialogConfiguration = null, MaterialAlertDialogConfiguration? customContentDialogConfiguration = null)
    {
        _alertConfiguration = dialogConfiguration;
        _loadingConfiguration = loadingDialogConfiguration;
        _snackbarConfiguration = snackbarConfiguration;
        _simpleConfiguration = simpleDialogConfiguration;
        _confirmationConfiguration = confirmationDialogConfiguration;
        _inputConfiguration = inputDialogConfiguration;
        _customConfiguration = customContentDialogConfiguration;
    }

    public async Task<bool?> ShowCustomContentAsync(View view, string message, string? title = null, string confirmingText = "Ok", string dismissiveText = "Cancel", MaterialAlertDialogConfiguration? configuration = null)
    {
        ArgumentNullException.ThrowIfNull(view);
        var host = new MaterialModalHost<bool?>(title, message, view,
            [(dismissiveText, () => false, false), (confirmingText, () => true, true)], configuration ?? _customConfiguration ?? new MaterialAlertDialogConfiguration());
        await host.ShowAsync();
        return await host.Result;
    }

    public Task SnackbarAsync(string message, int msDuration = MaterialSnackbar.DurationLong, MaterialSnackbarConfiguration? configuration = null) =>
        MaterialSnackbar.ShowAsync(message, msDuration, configuration ?? _snackbarConfiguration);

    public Task<bool> SnackbarAsync(string message, string actionButtonText, int msDuration = MaterialSnackbar.DurationLong, MaterialSnackbarConfiguration? configuration = null) =>
        MaterialSnackbar.ShowAsync(message, actionButtonText, msDuration, configuration ?? _snackbarConfiguration);

    internal static Page GetCurrentPage()
    {
        var page = Application.Current?.Windows.FirstOrDefault()?.Page
            ?? throw new InvalidOperationException("A visible MAUI window is required to show a Material dialog.");
        return page switch
        {
            Shell shell => shell.CurrentPage,
            NavigationPage navigation => navigation.CurrentPage,
            TabbedPage tabs when tabs.CurrentPage is NavigationPage navigation => navigation.CurrentPage,
            TabbedPage tabs => tabs.CurrentPage,
            _ => page
        };
    }

    private static void ValidateChoices(string title, IList<string> choices)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentNullException.ThrowIfNull(choices);
    }
}

/// <summary>Compatibility facade for the original static dialog API.</summary>
public static class MaterialDialogs
{
    public static Task ShowAlertAsync(string message, MaterialAlertDialogConfiguration? configuration = null) => MaterialDialog.Instance.AlertAsync(message, configuration);
    public static async Task<bool> ShowConfirmAsync(string message, string? title, string confirmingText = "Ok", string dismissiveText = "Cancel", MaterialAlertDialogConfiguration? configuration = null) =>
        await MaterialDialog.Instance.ConfirmAsync(message, title, confirmingText, dismissiveText, configuration) ?? false;
    public static Task ShowSnackbarAsync(string message, int msDuration = MaterialSnackbar.DurationLong, MaterialSnackbarConfiguration? configuration = null) =>
        MaterialDialog.Instance.SnackbarAsync(message, msDuration, configuration);
    public static Task<bool> ShowSnackbarAsync(string message, string actionButtonText, int msDuration = MaterialSnackbar.DurationLong, MaterialSnackbarConfiguration? configuration = null) =>
        MaterialDialog.Instance.SnackbarAsync(message, actionButtonText, msDuration, configuration);
}
