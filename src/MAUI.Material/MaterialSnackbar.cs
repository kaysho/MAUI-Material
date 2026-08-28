using MAUI.Material.Resources;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace MAUI.Material;

/// <summary>A temporary message surface shown at the bottom of the current window.</summary>
public sealed class MaterialSnackbar : ContentPage, IMaterialModalPage
{
    public const int DurationIndefinite = -1;
    public const int DurationLong = 2750;
    public const int DurationShort = 1500;

    private readonly MaterialLabel _message;
    private readonly TaskCompletionSource<bool> _completion = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private bool _dismissed;

    private MaterialSnackbar(string message, string? actionText, MaterialSnackbarConfiguration configuration)
    {
        BackgroundColor = configuration.ScrimColor ?? Colors.Transparent;
        Shell.SetNavBarIsVisible(this, false);
        _message = new MaterialLabel
        {
            Text = message,
            TypeScale = MaterialTypeScale.Body2,
            VerticalOptions = LayoutOptions.Center
        };
        if (configuration.MessageTextColor is not null)
        {
            _message.TextColor = configuration.MessageTextColor;
        }
        else
        {
            _message.SetDynamicResource(Label.TextColorProperty, MaterialConstants.Color.Surface);
        }
        if (configuration.MessageFontFamily is not null)
        {
            _message.FontFamily = configuration.MessageFontFamily;
        }

        var layout = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition(GridLength.Star),
                new ColumnDefinition(GridLength.Auto)
            },
            ColumnSpacing = 8
        };
        layout.Children.Add(_message);
        if (!string.IsNullOrWhiteSpace(actionText))
        {
            var action = new MaterialButton
            {
                Text = actionText,
                ButtonType = MaterialButtonType.Text,
                AllCaps = configuration.ButtonAllCaps
            };
            if (configuration.TintColor is not null)
            {
                action.TextColor = configuration.TintColor;
            }
            else
            {
                action.SetDynamicResource(Button.TextColorProperty, MaterialConstants.Color.Primary);
            }
            if (configuration.ButtonFontFamily is not null)
            {
                action.FontFamily = configuration.ButtonFontFamily;
            }
            action.Clicked += async (_, _) => await CloseAsync(true);
            Grid.SetColumn(action, 1);
            layout.Children.Add(action);
        }

        var card = new MaterialCard
        {
            Content = layout,
            Padding = new Thickness(16, 6),
            CornerRadius = configuration.CornerRadius,
            Elevation = 6,
            MaximumWidthRequest = 560,
            HorizontalOptions = LayoutOptions.Fill,
            VerticalOptions = LayoutOptions.End
        };
        if (configuration.BackgroundColor is not null)
        {
            card.BackgroundColor = configuration.BackgroundColor;
        }
        else
        {
            card.SetDynamicResource(VisualElement.BackgroundColorProperty, MaterialConstants.Color.OnSurface);
        }

        Content = new Grid
        {
            Padding = configuration.Margin,
            Children = { card }
        };
    }

    public string MessageText { get => _message.Text ?? string.Empty; set => _message.Text = value; }

    public static async Task ShowAsync(string message, int msDuration = DurationLong, MaterialSnackbarConfiguration? configuration = null) =>
        await ShowCoreAsync(message, null, msDuration, configuration);

    public static Task<bool> ShowAsync(string message, string actionButtonText, int msDuration = DurationLong, MaterialSnackbarConfiguration? configuration = null) =>
        ShowCoreAsync(message, actionButtonText, msDuration, configuration);

    internal static async Task<IMaterialModalPage> ShowLoadingAsync(string message, MaterialSnackbarConfiguration? configuration = null)
    {
        var snackbar = new MaterialSnackbar(message, null, configuration ?? new MaterialSnackbarConfiguration());
        await MaterialDialog.GetCurrentPage().Navigation.PushModalAsync(snackbar, false);
        return snackbar;
    }

    public async Task DismissAsync() => await CloseAsync(false);

    public void Dispose() => _completion.TrySetCanceled();

    private static async Task<bool> ShowCoreAsync(string message, string? actionText, int duration, MaterialSnackbarConfiguration? configuration)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(message);
        var snackbar = new MaterialSnackbar(message, actionText, configuration ?? new MaterialSnackbarConfiguration());
        await MaterialDialog.GetCurrentPage().Navigation.PushModalAsync(snackbar, false);

        if (duration > 0)
        {
            _ = Task.Run(async () =>
            {
                await Task.Delay(duration);
                await snackbar.Dispatcher.DispatchAsync(async () => await snackbar.CloseAsync(false));
            });
        }
        return await snackbar._completion.Task;
    }

    private async Task CloseAsync(bool actionInvoked)
    {
        if (_dismissed)
        {
            return;
        }
        _dismissed = true;
        _completion.TrySetResult(actionInvoked);
        await Navigation.PopModalAsync(false);
    }
}
