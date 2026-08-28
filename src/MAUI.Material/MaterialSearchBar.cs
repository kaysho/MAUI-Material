using System.Windows.Input;
using MAUI.Material.Resources;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;

namespace MAUI.Material;

/// <summary>A Material search field with submit and clear actions.</summary>
public class MaterialSearchBar : ContentView
{
    public static readonly BindableProperty TextProperty = BindableProperty.Create(
        nameof(Text), typeof(string), typeof(MaterialSearchBar), string.Empty, BindingMode.TwoWay, propertyChanged: OnTextChanged);

    public static readonly BindableProperty PlaceholderProperty = BindableProperty.Create(
        nameof(Placeholder), typeof(string), typeof(MaterialSearchBar), "Search", propertyChanged: OnPlaceholderChanged);

    public static readonly BindableProperty SearchCommandProperty = BindableProperty.Create(
        nameof(SearchCommand), typeof(ICommand), typeof(MaterialSearchBar));

    public static readonly BindableProperty SearchCommandParameterProperty = BindableProperty.Create(
        nameof(SearchCommandParameter), typeof(object), typeof(MaterialSearchBar));

    public static readonly BindableProperty TextColorProperty = BindableProperty.Create(
        nameof(TextColor), typeof(Color), typeof(MaterialSearchBar), null, propertyChanged: static (bindable, _, value) =>
            ((MaterialSearchBar)bindable)._entry.TextColor = (Color?)value);

    public static readonly BindableProperty PlaceholderColorProperty = BindableProperty.Create(
        nameof(PlaceholderColor), typeof(Color), typeof(MaterialSearchBar), null, propertyChanged: static (bindable, _, value) =>
            ((MaterialSearchBar)bindable)._entry.PlaceholderColor = (Color?)value);

    public static readonly BindableProperty FontSizeProperty = BindableProperty.Create(
        nameof(FontSize), typeof(double), typeof(MaterialSearchBar), 16d, propertyChanged: static (bindable, _, value) =>
            ((MaterialSearchBar)bindable)._entry.FontSize = (double)value);

    public static readonly BindableProperty FontFamilyProperty = BindableProperty.Create(
        nameof(FontFamily), typeof(string), typeof(MaterialSearchBar), null, propertyChanged: static (bindable, _, value) =>
            ((MaterialSearchBar)bindable)._entry.FontFamily = (string?)value);

    public static readonly BindableProperty ElevationProperty = BindableProperty.Create(
        nameof(Elevation), typeof(double), typeof(MaterialSearchBar), 1d, propertyChanged: static (bindable, _, value) =>
            ((MaterialSearchBar)bindable)._surface.Elevation = (double)value);

    public static readonly BindableProperty CornerRadiusProperty = BindableProperty.Create(
        nameof(CornerRadius), typeof(double), typeof(MaterialSearchBar), 24d, propertyChanged: static (bindable, _, value) =>
            ((MaterialSearchBar)bindable)._surface.CornerRadius = (double)value);

    private readonly MaterialBorderlessEntry _entry;
    private readonly MaterialButton _clearButton;
    private readonly Label _leading;
    private readonly MaterialSurface _surface;

    public MaterialSearchBar()
    {
        _entry = new MaterialBorderlessEntry
        {
            BackgroundColor = Colors.Transparent,
            ReturnType = ReturnType.Search,
            HorizontalOptions = LayoutOptions.Fill,
            VerticalOptions = LayoutOptions.Center,
            VerticalTextAlignment = TextAlignment.Center,
            Margin = 0,
            HeightRequest = 48
        };
        _entry.SetDynamicResource(Entry.TextColorProperty, MaterialConstants.Color.OnSurface);
        _entry.SetDynamicResource(Entry.PlaceholderColorProperty, MaterialConstants.Color.OnSurface);
        _entry.TextChanged += (_, args) =>
        {
            if (Text != args.NewTextValue)
            {
                Text = args.NewTextValue;
            }
        };
        _entry.Completed += (_, _) => Submit();

        _leading = new Label
        {
            Text = MaterialIcons.Magnify,
            FontFamily = MaterialIcons.FontFamily,
            FontSize = 22,
            VerticalTextAlignment = TextAlignment.Center,
            HorizontalTextAlignment = TextAlignment.Center,
            VerticalOptions = LayoutOptions.Center,
            HorizontalOptions = LayoutOptions.Center,
            Opacity = .7
        };
        _leading.SetDynamicResource(Label.TextColorProperty, MaterialConstants.Color.OnSurface);

        _clearButton = new MaterialButton
        {
            Text = MaterialIcons.Close,
            FontFamily = MaterialIcons.FontFamily,
            ButtonType = MaterialButtonType.Text,
            WidthRequest = 36,
            HeightRequest = 36,
            MinimumWidthRequest = 0,
            MinimumHeightRequest = 0,
            CornerRadius = 18,
            Padding = 0,
            Margin = 0,
            FontSize = 18,
            VerticalOptions = LayoutOptions.Center,
            HorizontalOptions = LayoutOptions.Center
        };
        _clearButton.SetDynamicResource(Button.TextColorProperty, MaterialConstants.Color.OnSurface);
        _clearButton.Clicked += (_, _) =>
        {
            Text = string.Empty;
            _entry.Focus();
        };

        var grid = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition(40),
                new ColumnDefinition(GridLength.Star),
                new ColumnDefinition(40)
            },
            RowDefinitions =
            {
                new RowDefinition(GridLength.Star)
            },
            Padding = new Thickness(8, 0),
            HeightRequest = 48,
            MinimumHeightRequest = 48,
            VerticalOptions = LayoutOptions.Center
        };

        grid.Add(_leading);
        grid.Add(_entry, 1);
        grid.Add(_clearButton, 2);

        _surface = new MaterialSurface
        {
            Content = grid,
            CornerRadius = CornerRadius,
            Elevation = Elevation,
            Padding = 0,
            HeightRequest = 48,
            MinimumHeightRequest = 48,
            VerticalOptions = LayoutOptions.Center
        };

        Content = _surface;
        Refresh();
    }

    public event EventHandler? SearchButtonPressed;
    public string Text { get => (string)GetValue(TextProperty); set => SetValue(TextProperty, value); }
    public string Placeholder { get => (string)GetValue(PlaceholderProperty); set => SetValue(PlaceholderProperty, value); }
    public ICommand? SearchCommand { get => (ICommand?)GetValue(SearchCommandProperty); set => SetValue(SearchCommandProperty, value); }
    public object? SearchCommandParameter { get => GetValue(SearchCommandParameterProperty); set => SetValue(SearchCommandParameterProperty, value); }
    public Color? TextColor { get => (Color?)GetValue(TextColorProperty); set => SetValue(TextColorProperty, value); }
    public Color? PlaceholderColor { get => (Color?)GetValue(PlaceholderColorProperty); set => SetValue(PlaceholderColorProperty, value); }
    public double FontSize { get => (double)GetValue(FontSizeProperty); set => SetValue(FontSizeProperty, value); }
    public string? FontFamily { get => (string?)GetValue(FontFamilyProperty); set => SetValue(FontFamilyProperty, value); }
    public double Elevation { get => (double)GetValue(ElevationProperty); set => SetValue(ElevationProperty, value); }
    public double CornerRadius { get => (double)GetValue(CornerRadiusProperty); set => SetValue(CornerRadiusProperty, value); }

    public void Submit()
    {
        SearchButtonPressed?.Invoke(this, EventArgs.Empty);
        var parameter = SearchCommandParameter ?? Text;
        if (SearchCommand?.CanExecute(parameter) == true)
        {
            SearchCommand.Execute(parameter);
        }
    }

    private static void OnTextChanged(BindableObject bindable, object oldValue, object newValue) => ((MaterialSearchBar)bindable).Refresh();
    private static void OnPlaceholderChanged(BindableObject bindable, object oldValue, object newValue) => ((MaterialSearchBar)bindable)._entry.Placeholder = (string)newValue;

    private void Refresh()
    {
        if (_entry.Text != Text)
        {
            _entry.Text = Text;
        }

        _entry.Placeholder = Placeholder;
        _clearButton.IsVisible = !string.IsNullOrEmpty(Text);
    }
}
