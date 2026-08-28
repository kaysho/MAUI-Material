using Microsoft.Maui.Controls;

namespace MAUI.Material;

public interface IMaterialDialog
{
    Task AlertAsync(string message, MaterialAlertDialogConfiguration? configuration = null);
    Task AlertAsync(string message, string? title, MaterialAlertDialogConfiguration? configuration = null);
    Task AlertAsync(string message, string? title, string acknowledgementText, MaterialAlertDialogConfiguration? configuration = null);
    Task<bool?> ConfirmAsync(string message, string? title = null, string confirmingText = "Ok", string dismissiveText = "Cancel", MaterialAlertDialogConfiguration? configuration = null);
    Task<string> InputAsync(string? title = null, string? message = null, string? inputText = null, string inputPlaceholder = "Enter input", string confirmingText = "Ok", string dismissiveText = "Cancel", MaterialInputDialogConfiguration? configuration = null);
    Task<IMaterialModalPage> LoadingDialogAsync(string message, MaterialLoadingDialogConfiguration? configuration = null);
    Task<IMaterialModalPage> LoadingDialogAsync(string message, string lottieAnimation, MaterialLoadingDialogConfiguration? configuration = null);
    Task<IMaterialModalPage> LoadingSnackbarAsync(string message, MaterialSnackbarConfiguration? configuration = null);
    Task<int> SelectActionAsync(IList<string> actions, MaterialSimpleDialogConfiguration? configuration = null);
    Task<int> SelectActionAsync(string? title, IList<string> actions, MaterialSimpleDialogConfiguration? configuration = null);
    Task<int> SelectChoiceAsync(string title, IList<string> choices, string confirmingText = "Ok", string dismissiveText = "Cancel", MaterialConfirmationDialogConfiguration? configuration = null, bool closeOnSelection = false);
    Task<int> SelectChoiceAsync(string title, IList<string> choices, int selectedIndex, string confirmingText = "Ok", string dismissiveText = "Cancel", MaterialConfirmationDialogConfiguration? configuration = null, bool closeOnSelection = false);
    Task<int[]> SelectChoicesAsync(string title, IList<string> choices, string confirmingText = "Ok", string dismissiveText = "Cancel", MaterialConfirmationDialogConfiguration? configuration = null);
    Task<int[]> SelectChoicesAsync(string title, IList<string> choices, IList<int> selectedIndices, string confirmingText = "Ok", string dismissiveText = "Cancel", MaterialConfirmationDialogConfiguration? configuration = null);
    void SetGlobalStyles(MaterialAlertDialogConfiguration? dialogConfiguration = null, MaterialLoadingDialogConfiguration? loadingDialogConfiguration = null, MaterialSnackbarConfiguration? snackbarConfiguration = null, MaterialSimpleDialogConfiguration? simpleDialogConfiguration = null, MaterialConfirmationDialogConfiguration? confirmationDialogConfiguration = null, MaterialInputDialogConfiguration? inputDialogConfiguration = null, MaterialAlertDialogConfiguration? customContentDialogConfiguration = null);
    Task<bool?> ShowCustomContentAsync(View view, string message, string? title = null, string confirmingText = "Ok", string dismissiveText = "Cancel", MaterialAlertDialogConfiguration? configuration = null);
    Task SnackbarAsync(string message, int msDuration = MaterialSnackbar.DurationLong, MaterialSnackbarConfiguration? configuration = null);
    Task<bool> SnackbarAsync(string message, string actionButtonText, int msDuration = MaterialSnackbar.DurationLong, MaterialSnackbarConfiguration? configuration = null);
}
