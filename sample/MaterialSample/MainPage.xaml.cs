using MAUI.Material;

namespace MaterialSample
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();

            ThemeGroup.Choices = ["System default", "Light", "Dark"];
            ThemeGroup.SelectedIndex = 0;
            ThemeGroup.SelectedIndexChanged += OnThemeChanged;
            ComponentGroup.Choices = ["Buttons", "Cards", "Text fields"];
            ComponentGroup.SelectedIndices = [0, 1, 2];
            OptionsMenu.Choices = new List<string> { "Refresh", "Settings", "About" };
            SampleTabs.Items = new List<string> { "Overview", "Controls", "Theme" };
            DensitySegments.Choices = new List<string> { "Compact", "Comfortable", "Spacious" };
        }

        private void OnThemeChanged(object? sender, SelectedIndexChangedEventArgs e)
        {
            switch (e.Index)
            {
                case 0:
                    Material.SetTheme(AppTheme.Unspecified);
                    break;
                case 1:
                    Material.SetTheme(AppTheme.Light);
                    break;
                case 2:
                    Material.SetTheme(AppTheme.Dark);
                    break;
            }
        }

        private void OnCounterClicked(object? sender, EventArgs e)
        {
            count++;

            if (count == 1)
                CounterBtn.Text = $"Clicked {count} time";
            else
                CounterBtn.Text = $"Clicked {count} times";

            SemanticScreenReader.Announce(CounterBtn.Text);
        }

        private async void OnShowSnackbarClicked(object? sender, EventArgs e)
        {
            var actionInvoked = await MAUI.Material.MaterialDialog.Instance.SnackbarAsync(
                "The Material snackbar is running in the Material sample.",
                "Got it");
            DialogResultLabel.Text = actionInvoked ? "Snackbar action selected" : "Snackbar dismissed";
        }

        private async void OnShowDialogClicked(object? sender, EventArgs e)
        {
            var confirmed = await MAUI.Material.MaterialDialog.Instance.ConfirmAsync(
                "This dialog is composed from the ported Material controls.",
                "Material dialog");
            DialogResultLabel.Text = confirmed == true ? "Dialog confirmed" : "Dialog cancelled";
        }

        private async void OnShowLoadingDialogClicked(object? sender, EventArgs e)
        {
            var loadingDialog = await MAUI.Material.MaterialDialog.Instance.LoadingDialogAsync(
                "Loading Material components…",
                "material_loading.json");
            await Task.Delay(2000);
            await loadingDialog.DismissAsync();
            DialogResultLabel.Text = "Lottie loading dialog completed";
        }

        private void OnChipActionTapped(object? sender, EventArgs e)
        {
            RemovableChip.IsVisible = false;
        }

        private void OnMenuSelected(object? sender, MAUI.Material.MenuSelectedEventArgs e)
        {
            DialogResultLabel.Text = $"Menu item {e.Result.Index + 1} selected";
        }

        private void OnOpenBottomSheetClicked(object? sender, EventArgs e) => SampleBottomSheet.Open();

        private void OnCloseBottomSheetClicked(object? sender, EventArgs e) => SampleBottomSheet.Close();

        private void OnFloatingActionClicked(object? sender, EventArgs e)
        {
            DialogResultLabel.Text = "Floating action selected";
        }

        private void OnBannerActionInvoked(object? sender, EventArgs e)
        {
            SampleBanner.IsOpen = false;
            DialogResultLabel.Text = "Banner action accepted";
        }

        private void OnSearchButtonPressed(object? sender, EventArgs e)
        {
            DialogResultLabel.Text = $"Searching for ‘{SampleSearchBar.Text}’";
        }
    }
}
