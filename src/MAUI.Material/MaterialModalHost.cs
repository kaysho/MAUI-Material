using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using MAUI.Material.Resources;

namespace MAUI.Material;

internal sealed class MaterialModalHost<TResult> : ContentPage, IMaterialModalPage
{
    private readonly TaskCompletionSource<TResult> _completion = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private readonly MaterialLabel _messageLabel;
    private bool _dismissed;

    public MaterialModalHost(
        string? title,
        string? message,
        View? body,
        IEnumerable<(string Text, Func<TResult> Result, bool Primary)> actions,
        BaseMaterialModalDialogConfiguration configuration)
    {
        BackgroundColor = configuration.ScrimColor ?? Color.FromArgb("#51000000");
        Shell.SetNavBarIsVisible(this, false);

        var content = new VerticalStackLayout { Spacing = 16 };
        if (!string.IsNullOrWhiteSpace(title))
        {
            var titleLabel = new MaterialLabel
            {
                Text = title,
                TypeScale = MaterialTypeScale.H6
            };
            var titleColor = configuration switch
            {
                MaterialAlertDialogConfiguration alert => alert.TitleTextColor,
                BaseMaterialListDialogConfiguration list => list.TitleTextColor,
                _ => null
            };
            var titleFont = configuration switch
            {
                MaterialAlertDialogConfiguration alert => alert.TitleFontFamily,
                BaseMaterialListDialogConfiguration list => list.TitleFontFamily,
                _ => null
            };
            if (titleColor is not null)
            {
                titleLabel.TextColor = titleColor;
            }
            else
            {
                titleLabel.SetDynamicResource(Label.TextColorProperty, MaterialConstants.Color.OnSurface);
            }
            if (titleFont is not null)
            {
                titleLabel.FontFamily = titleFont;
            }
            content.Add(titleLabel);
        }

        _messageLabel = new MaterialLabel
        {
            Text = message,
            TypeScale = MaterialTypeScale.Body1,
            IsVisible = !string.IsNullOrWhiteSpace(message)
        };
        var msgColor = configuration is BaseMaterialDialogConfiguration dialog ? dialog.MessageTextColor : null;
        var msgFont = configuration is BaseMaterialDialogConfiguration dialogConfig ? dialogConfig.MessageFontFamily : null;
        if (msgColor is not null)
        {
            _messageLabel.TextColor = msgColor;
        }
        else
        {
            _messageLabel.SetDynamicResource(Label.TextColorProperty, MaterialConstants.Color.OnSurface);
            _messageLabel.Opacity = 0.75;
        }
        if (msgFont is not null)
        {
            _messageLabel.FontFamily = msgFont;
        }
        content.Add(_messageLabel);

        if (body is not null)
        {
            content.Add(body);
        }

        var buttons = new HorizontalStackLayout { Spacing = 8, HorizontalOptions = LayoutOptions.End };
        var buttonFont = configuration switch
        {
            MaterialAlertDialogConfiguration alert => alert.ButtonFontFamily,
            MaterialConfirmationDialogConfiguration confirm => confirm.ButtonFontFamily,
            _ => null
        };
        var allCaps = configuration switch
        {
            MaterialAlertDialogConfiguration alert => alert.ButtonAllCaps,
            MaterialConfirmationDialogConfiguration confirm => confirm.ButtonAllCaps,
            _ => true
        };

        foreach (var action in actions)
        {
            var captured = action;
            var button = new MaterialButton
            {
                Text = action.Text,
                ButtonType = MaterialButtonType.Text,
                AllCaps = allCaps
            };
            if (configuration.TintColor is not null)
            {
                button.TextColor = configuration.TintColor;
            }
            else
            {
                button.SetDynamicResource(Button.TextColorProperty, MaterialConstants.Color.Primary);
            }
            if (buttonFont is not null)
            {
                button.FontFamily = buttonFont;
            }
            button.Clicked += async (_, _) => await CloseAsync(captured.Result());
            buttons.Add(button);
        }
        if (buttons.Count > 0)
        {
            content.Add(buttons);
        }

        var card = new MaterialCard
        {
            Content = content,
            Padding = 24,
            Margin = configuration.Margin,
            CornerRadius = configuration.CornerRadius,
            Elevation = 8,
            MaximumWidthRequest = 560,
            HorizontalOptions = LayoutOptions.Fill,
            VerticalOptions = LayoutOptions.Center
        };
        if (configuration.BackgroundColor is not null)
        {
            card.BackgroundColor = configuration.BackgroundColor;
        }
        else
        {
            card.SetDynamicResource(VisualElement.BackgroundColorProperty, MaterialConstants.Color.Surface);
        }
        Content = new Grid { Children = { card } };
    }

    public Task<TResult> Result => _completion.Task;

    public string MessageText
    {
        get => _messageLabel.Text ?? string.Empty;
        set
        {
            _messageLabel.Text = value;
            _messageLabel.IsVisible = !string.IsNullOrWhiteSpace(value);
        }
    }

    public async Task ShowAsync()
    {
        var page = MaterialDialog.GetCurrentPage();
        await page.Navigation.PushModalAsync(this, false);
    }

    public Task DismissAsync() => CloseWithoutResultAsync();

    public void Dispose() => _completion.TrySetCanceled();

    internal async Task CloseAsync(TResult result)
    {
        if (_dismissed)
        {
            return;
        }
        _dismissed = true;
        _completion.TrySetResult(result);
        await Navigation.PopModalAsync(false);
    }

    private async Task CloseWithoutResultAsync()
    {
        if (_dismissed)
        {
            return;
        }
        _dismissed = true;
        _completion.TrySetCanceled();
        await Navigation.PopModalAsync(false);
    }
}
