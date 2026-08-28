using MAUI.Material.Resources;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;

namespace MAUI.Material;

/// <summary>A Material radio selection control with an optional text label.</summary>
public class MaterialRadioButton : ContentView
{
    public static readonly BindableProperty FontFamilyProperty = BindableProperty.Create(
        nameof(FontFamily), typeof(string), typeof(MaterialRadioButton), string.Empty,
        propertyChanged: static (bindable, _, value) => ((MaterialRadioButton)bindable)._label.FontFamily = (string?)value);

    public static readonly BindableProperty FontSizeProperty = BindableProperty.Create(
        nameof(FontSize), typeof(double), typeof(MaterialRadioButton), 16.0,
        propertyChanged: static (bindable, _, value) => ((MaterialRadioButton)bindable)._label.FontSize = (double)value);

    public static readonly BindableProperty HorizontalSpacingProperty = BindableProperty.Create(
        nameof(HorizontalSpacing), typeof(double), typeof(MaterialRadioButton), 0.0,
        propertyChanged: static (bindable, _, _) => ((MaterialRadioButton)bindable).UpdateLabelMargin());

    public static readonly BindableProperty IsSelectedProperty = BindableProperty.Create(
        nameof(IsSelected), typeof(bool), typeof(MaterialRadioButton), false, BindingMode.TwoWay,
        propertyChanged: static (bindable, _, _) => ((MaterialRadioButton)bindable).UpdateSelection());

    public static readonly BindableProperty SelectedChangeCommandProperty = BindableProperty.Create(
        nameof(SelectedChangeCommand), typeof(Command<bool>), typeof(MaterialRadioButton));

    public static readonly BindableProperty SelectedColorProperty = BindableProperty.Create(
        nameof(SelectedColor), typeof(Color), typeof(MaterialRadioButton), Colors.Black,
        propertyChanged: static (bindable, _, _) => ((MaterialRadioButton)bindable).UpdateSelectionVisual());

    public static readonly BindableProperty TextColorProperty = BindableProperty.Create(
        nameof(TextColor), typeof(Color), typeof(MaterialRadioButton), Colors.Black,
        propertyChanged: static (bindable, _, value) => ((MaterialRadioButton)bindable)._label.TextColor = (Color)value);

    public static readonly BindableProperty TextProperty = BindableProperty.Create(
        nameof(Text), typeof(string), typeof(MaterialRadioButton), string.Empty,
        propertyChanged: static (bindable, _, value) => ((MaterialRadioButton)bindable).UpdateText((string?)value));

    public static readonly BindableProperty UnselectedColorProperty = BindableProperty.Create(
        nameof(UnselectedColor), typeof(Color), typeof(MaterialRadioButton), Color.FromArgb("#84000000"),
        propertyChanged: static (bindable, _, _) => ((MaterialRadioButton)bindable).UpdateSelectionVisual());

    private readonly Ellipse _outerCircle;
    private readonly Ellipse _innerCircle;
    private readonly MaterialLabel _label;

    public MaterialRadioButton()
    {
        _outerCircle = new Ellipse
        {
            WidthRequest = 20,
            HeightRequest = 20,
            StrokeThickness = 2,
            HorizontalOptions = LayoutOptions.Center,
            VerticalOptions = LayoutOptions.Center,
            InputTransparent = true
        };
        _innerCircle = new Ellipse
        {
            WidthRequest = 10,
            HeightRequest = 10,
            HorizontalOptions = LayoutOptions.Center,
            VerticalOptions = LayoutOptions.Center,
            InputTransparent = true
        };
        _label = new MaterialLabel
        {
            TypeScale = MaterialTypeScale.Body1,
            VerticalOptions = LayoutOptions.Center,
            InputTransparent = true
        };

        var indicator = new Grid
        {
            WidthRequest = 48,
            HeightRequest = 48,
            Children = { _outerCircle, _innerCircle }
        };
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

    public string? FontFamily
    {
        get => (string?)GetValue(FontFamilyProperty);
        set => SetValue(FontFamilyProperty, value);
    }

    public double FontSize
    {
        get => (double)GetValue(FontSizeProperty);
        set => SetValue(FontSizeProperty, value);
    }

    public double HorizontalSpacing
    {
        get => (double)GetValue(HorizontalSpacingProperty);
        set => SetValue(HorizontalSpacingProperty, value);
    }

    public bool IsSelected
    {
        get => (bool)GetValue(IsSelectedProperty);
        set => SetValue(IsSelectedProperty, value);
    }

    public Command<bool>? SelectedChangeCommand
    {
        get => (Command<bool>?)GetValue(SelectedChangeCommandProperty);
        set => SetValue(SelectedChangeCommandProperty, value);
    }

    public Color SelectedColor
    {
        get => (Color)GetValue(SelectedColorProperty);
        set => SetValue(SelectedColorProperty, value);
    }

    public string? Text
    {
        get => (string?)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public Color TextColor
    {
        get => (Color)GetValue(TextColorProperty);
        set => SetValue(TextColorProperty, value);
    }

    public Color UnselectedColor
    {
        get => (Color)GetValue(UnselectedColorProperty);
        set => SetValue(UnselectedColorProperty, value);
    }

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
        _outerCircle.Stroke = new SolidColorBrush(color);
        _innerCircle.Fill = new SolidColorBrush(SelectedColor);
        _innerCircle.IsVisible = IsSelected;
    }
}
