using MAUI.Material.Resources;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace MAUI.Material;

/// <summary>Shared configuration for Material radio-button and checkbox groups.</summary>
public abstract class BaseMaterialSelectionControlGroup : ContentView
{
    public static readonly BindableProperty ChoicesProperty = BindableProperty.Create(
        nameof(Choices), typeof(IList<string>), typeof(BaseMaterialSelectionControlGroup), default(IList<string>),
        propertyChanged: OnConfigurationChanged);
    public static readonly BindableProperty FontFamilyProperty = BindableProperty.Create(
        nameof(FontFamily), typeof(string), typeof(BaseMaterialSelectionControlGroup), string.Empty,
        propertyChanged: OnConfigurationChanged);
    public static readonly BindableProperty FontSizeProperty = BindableProperty.Create(
        nameof(FontSize), typeof(double), typeof(BaseMaterialSelectionControlGroup), 16d,
        propertyChanged: OnConfigurationChanged);
    public static readonly BindableProperty HorizontalSpacingProperty = BindableProperty.Create(
        nameof(HorizontalSpacing), typeof(double), typeof(BaseMaterialSelectionControlGroup), 0d,
        propertyChanged: OnConfigurationChanged);
    public static readonly BindableProperty SelectedColorProperty = BindableProperty.Create(
        nameof(SelectedColor), typeof(Color), typeof(BaseMaterialSelectionControlGroup), Colors.Black,
        propertyChanged: OnConfigurationChanged);
    public static readonly BindableProperty TextColorProperty = BindableProperty.Create(
        nameof(TextColor), typeof(Color), typeof(BaseMaterialSelectionControlGroup), Colors.Black,
        propertyChanged: OnConfigurationChanged);
    public static readonly BindableProperty UnselectedColorProperty = BindableProperty.Create(
        nameof(UnselectedColor), typeof(Color), typeof(BaseMaterialSelectionControlGroup), Color.FromArgb("#84000000"),
        propertyChanged: OnConfigurationChanged);
    public static readonly BindableProperty VerticalSpacingProperty = BindableProperty.Create(
        nameof(VerticalSpacing), typeof(double), typeof(BaseMaterialSelectionControlGroup), 0d,
        propertyChanged: OnConfigurationChanged);

    protected readonly VerticalStackLayout SelectionList = new() { Spacing = 0 };

    protected BaseMaterialSelectionControlGroup()
    {
        Content = SelectionList;
        SetDynamicResource(FontFamilyProperty, MaterialConstants.FontFamily.Body1);
        SetDynamicResource(FontSizeProperty, "Material.FontSize.Body1");
        SetDynamicResource(SelectedColorProperty, MaterialConstants.Color.Secondary);
        SetDynamicResource(TextColorProperty, MaterialConstants.Color.OnSurface);
    }

    protected BaseMaterialSelectionControlGroup(IList<string> choices) : this() => Choices = choices;

    public IList<string>? Choices { get => (IList<string>?)GetValue(ChoicesProperty); set => SetValue(ChoicesProperty, value); }
    public string? FontFamily { get => (string?)GetValue(FontFamilyProperty); set => SetValue(FontFamilyProperty, value); }
    public double FontSize { get => (double)GetValue(FontSizeProperty); set => SetValue(FontSizeProperty, value); }
    public double HorizontalSpacing { get => (double)GetValue(HorizontalSpacingProperty); set => SetValue(HorizontalSpacingProperty, value); }
    public Color SelectedColor { get => (Color)GetValue(SelectedColorProperty); set => SetValue(SelectedColorProperty, value); }
    public Color TextColor { get => (Color)GetValue(TextColorProperty); set => SetValue(TextColorProperty, value); }
    public Color UnselectedColor { get => (Color)GetValue(UnselectedColorProperty); set => SetValue(UnselectedColorProperty, value); }
    public double VerticalSpacing { get => (double)GetValue(VerticalSpacingProperty); set => SetValue(VerticalSpacingProperty, value); }

    protected abstract void CreateChoices();

    protected override void OnPropertyChanged(string? propertyName = null)
    {
        base.OnPropertyChanged(propertyName);
        if (propertyName == nameof(IsEnabled))
        {
            Opacity = IsEnabled ? 1 : 0.38;
        }
    }

    private static void OnConfigurationChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var group = (BaseMaterialSelectionControlGroup)bindable;
        if (group.SelectionList is not null)
        {
            group.CreateChoices();
        }
    }
}
