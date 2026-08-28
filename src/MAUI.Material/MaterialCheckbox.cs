using MAUI.Material.Resources;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;

namespace MAUI.Material;

/// <summary>A Material checkbox with an optional text label.</summary>
public class MaterialCheckbox : ContentView
{
    public static readonly BindableProperty FontFamilyProperty = BindableProperty.Create(
        nameof(FontFamily), typeof(string), typeof(MaterialCheckbox), string.Empty,
        propertyChanged: static (b, _, value) => ((MaterialCheckbox)b)._label.FontFamily = (string?)value);
    public static readonly BindableProperty FontSizeProperty = BindableProperty.Create(
        nameof(FontSize), typeof(double), typeof(MaterialCheckbox), 16.0,
        propertyChanged: static (b, _, value) => ((MaterialCheckbox)b)._label.FontSize = (double)value);
    public static readonly BindableProperty HorizontalSpacingProperty = BindableProperty.Create(
        nameof(HorizontalSpacing), typeof(double), typeof(MaterialCheckbox), 0.0,
        propertyChanged: static (b, _, _) => ((MaterialCheckbox)b).UpdateLabelMargin());
    public static readonly BindableProperty IsSelectedProperty = BindableProperty.Create(
        nameof(IsSelected), typeof(bool), typeof(MaterialCheckbox), false, BindingMode.TwoWay,
        propertyChanged: static (b, _, _) => ((MaterialCheckbox)b).UpdateSelection());
    public static readonly BindableProperty SelectedChangeCommandProperty = BindableProperty.Create(
        nameof(SelectedChangeCommand), typeof(Command<bool>), typeof(MaterialCheckbox));
    public static readonly BindableProperty SelectedColorProperty = BindableProperty.Create(
        nameof(SelectedColor), typeof(Color), typeof(MaterialCheckbox), Colors.Black,
        propertyChanged: static (b, _, _) => ((MaterialCheckbox)b).UpdateSelectionVisual());
    public static readonly BindableProperty TextColorProperty = BindableProperty.Create(
        nameof(TextColor), typeof(Color), typeof(MaterialCheckbox), Colors.Black,
        propertyChanged: static (b, _, value) => ((MaterialCheckbox)b)._label.TextColor = (Color)value);
    public static readonly BindableProperty TextProperty = BindableProperty.Create(
        nameof(Text), typeof(string), typeof(MaterialCheckbox), string.Empty,
        propertyChanged: static (b, _, value) => ((MaterialCheckbox)b).UpdateText((string?)value));
    public static readonly BindableProperty UnselectedColorProperty = BindableProperty.Create(
        nameof(UnselectedColor), typeof(Color), typeof(MaterialCheckbox), Color.FromArgb("#84000000"),
        propertyChanged: static (b, _, _) => ((MaterialCheckbox)b).UpdateSelectionVisual());

    private readonly Border _box;
    private readonly Label _checkmark;
    private readonly MaterialLabel _label;

    public MaterialCheckbox()
    {
        _box = new Border
        {
            WidthRequest = 18,
            HeightRequest = 18,
            Padding = 0,
            StrokeThickness = 2,
            StrokeShape = new RoundRectangle { CornerRadius = new CornerRadius(2) },
            HorizontalOptions = LayoutOptions.Center,
            VerticalOptions = LayoutOptions.Center,
            InputTransparent = true
        };
        _checkmark = new Label
        {
            Text = MaterialIcons.Check,
            FontFamily = MaterialIcons.FontFamily,
            FontSize = 14,
            FontAttributes = FontAttributes.Bold,
            TextColor = Colors.White,
            HorizontalTextAlignment = TextAlignment.Center,
            VerticalTextAlignment = TextAlignment.Center,
            InputTransparent = true
        };
        _box.Content = _checkmark;
        _label = new MaterialLabel
        {
            TypeScale = MaterialTypeScale.Body1,
            VerticalOptions = LayoutOptions.Center,
            InputTransparent = true
        };

        var indicator = new Grid { WidthRequest = 48, HeightRequest = 48, Children = { _box } };
        var layout = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition(GridLength.Auto),
                new ColumnDefinition(GridLength.Star)
            },
            ColumnSpacing = 0,
            Children = { indicator }
        };
        Grid.SetColumn(_label, 1);
        layout.Children.Add(_label);
        Content = layout;
        GestureRecognizers.Add(new TapGestureRecognizer
        {
            Command = new Command(() =>
            {
                if (IsEnabled)
                {
                    IsSelected = !IsSelected;
                }
            })
        });

        SetDynamicResource(FontFamilyProperty, MaterialConstants.FontFamily.Body1);
        SetDynamicResource(FontSizeProperty, "Material.FontSize.Body1");
        SetDynamicResource(SelectedColorProperty, MaterialConstants.Color.Secondary);
        SetDynamicResource(TextColorProperty, MaterialConstants.Color.OnSurface);
        UpdateLabelMargin();
        UpdateText(Text);
        UpdateSelectionVisual();
    }

    public event EventHandler<SelectedChangedEventArgs>? SelectedChanged;

    public string? FontFamily { get => (string?)GetValue(FontFamilyProperty); set => SetValue(FontFamilyProperty, value); }
    public double FontSize { get => (double)GetValue(FontSizeProperty); set => SetValue(FontSizeProperty, value); }
    public double HorizontalSpacing { get => (double)GetValue(HorizontalSpacingProperty); set => SetValue(HorizontalSpacingProperty, value); }
    public bool IsSelected { get => (bool)GetValue(IsSelectedProperty); set => SetValue(IsSelectedProperty, value); }
    public Command<bool>? SelectedChangeCommand { get => (Command<bool>?)GetValue(SelectedChangeCommandProperty); set => SetValue(SelectedChangeCommandProperty, value); }
    public Color SelectedColor { get => (Color)GetValue(SelectedColorProperty); set => SetValue(SelectedColorProperty, value); }
    public string? Text { get => (string?)GetValue(TextProperty); set => SetValue(TextProperty, value); }
    public Color TextColor { get => (Color)GetValue(TextColorProperty); set => SetValue(TextColorProperty, value); }
    public Color UnselectedColor { get => (Color)GetValue(UnselectedColorProperty); set => SetValue(UnselectedColorProperty, value); }

    protected override void OnPropertyChanged(string? propertyName = null)
    {
        base.OnPropertyChanged(propertyName);
        if (propertyName == nameof(IsEnabled))
        {
            Opacity = IsEnabled ? 1 : 0.38;
        }
    }

    private void UpdateLabelMargin() => _label.Margin = new Thickness(HorizontalSpacing, 0, 0, 0);
    private void UpdateText(string? text)
    {
        _label.Text = text;
        _label.IsVisible = !string.IsNullOrEmpty(text);
    }
    private void UpdateSelection()
    {
        UpdateSelectionVisual();
        SelectedChanged?.Invoke(this, new SelectedChangedEventArgs(IsSelected));
        SelectedChangeCommand?.Execute(IsSelected);
    }
    private void UpdateSelectionVisual()
    {
        var color = IsSelected ? SelectedColor : UnselectedColor;
        _box.Stroke = new SolidColorBrush(color);
        _box.BackgroundColor = IsSelected ? SelectedColor : Colors.Transparent;
        _checkmark.IsVisible = IsSelected;
    }
}
