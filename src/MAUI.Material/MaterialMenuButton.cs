using System.Collections;
using MAUI.Material.Resources;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace MAUI.Material;

/// <summary>An icon button that opens a temporary single-choice menu.</summary>
public class MaterialMenuButton : MaterialIconButton
{
    public static readonly BindableProperty ChoicesProperty = BindableProperty.Create(nameof(Choices), typeof(IList), typeof(MaterialMenuButton));
    public static readonly BindableProperty MenuBackgroundColorProperty = BindableProperty.Create(nameof(MenuBackgroundColor), typeof(Color), typeof(MaterialMenuButton), Colors.White);
    public static readonly BindableProperty MenuCornerRadiusProperty = BindableProperty.Create(nameof(MenuCornerRadius), typeof(float), typeof(MaterialMenuButton), 4f);
    public new static readonly BindableProperty CommandParameterProperty = BindableProperty.Create(nameof(CommandParameter), typeof(object), typeof(MaterialMenuButton));
    public new static readonly BindableProperty CommandProperty = BindableProperty.Create(nameof(Command), typeof(Command<MaterialMenuResult>), typeof(MaterialMenuButton));
    public static readonly BindableProperty MenuTextColorProperty = BindableProperty.Create(nameof(MenuTextColor), typeof(Color), typeof(MaterialMenuButton), Colors.Black);
    public static readonly BindableProperty MenuTextFontFamilyProperty = BindableProperty.Create(nameof(MenuTextFontFamily), typeof(string), typeof(MaterialMenuButton));

    public MaterialMenuButton()
    {
        SetDynamicResource(MenuBackgroundColorProperty, MaterialConstants.Color.Surface);
        SetDynamicResource(MenuTextColorProperty, MaterialConstants.Color.OnSurface);
    }

    public event EventHandler<MenuSelectedEventArgs>? MenuSelected;

    public IList? Choices { get => (IList?)GetValue(ChoicesProperty); set => SetValue(ChoicesProperty, value); }
    public Color MenuBackgroundColor { get => (Color)GetValue(MenuBackgroundColorProperty); set => SetValue(MenuBackgroundColorProperty, value); }
    public float MenuCornerRadius { get => (float)GetValue(MenuCornerRadiusProperty); set => SetValue(MenuCornerRadiusProperty, value); }
    public new Command<MaterialMenuResult>? Command { get => (Command<MaterialMenuResult>?)GetValue(CommandProperty); set => SetValue(CommandProperty, value); }
    public new object? CommandParameter { get => GetValue(CommandParameterProperty); set => SetValue(CommandParameterProperty, value); }
    public Color MenuTextColor { get => (Color)GetValue(MenuTextColorProperty); set => SetValue(MenuTextColorProperty, value); }
    public string? MenuTextFontFamily { get => (string?)GetValue(MenuTextFontFamilyProperty); set => SetValue(MenuTextFontFamilyProperty, value); }

    protected override async void OnButtonClicked(bool handled)
    {
        base.OnButtonClicked(false);
        if (Choices is null || Choices.Count == 0)
        {
            throw new InvalidOperationException($"{nameof(Choices)} must contain at least one menu item.");
        }

        var labels = Choices.Cast<object?>().Select(item => item is MaterialMenuItem menuItem ? menuItem.Text ?? string.Empty : item?.ToString() ?? string.Empty).ToList();
        var selected = await MaterialDialog.Instance.SelectActionAsync(labels, new MaterialSimpleDialogConfiguration
        {
            BackgroundColor = MenuBackgroundColor,
            CornerRadius = MenuCornerRadius,
            TextColor = MenuTextColor,
            TextFontFamily = MenuTextFontFamily
        });
        var result = new MaterialMenuResult(selected, selected >= 0 ? CommandParameter : null);
        Command?.Execute(result);
        MenuSelected?.Invoke(this, new MenuSelectedEventArgs(result));
    }
}
