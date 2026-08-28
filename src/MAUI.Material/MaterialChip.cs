using System.Windows.Input;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;

namespace MAUI.Material;

/// <summary>A compact element representing an input, attribute, or action.</summary>
public class MaterialChip : ContentView
{
    public static readonly new BindableProperty BackgroundColorProperty = Property<Color?>(nameof(BackgroundColor), Color.FromArgb("#E0E0E0"));
    public static readonly BindableProperty ActionImageProperty = Property<ImageSource?>(nameof(ActionImage), null);
    public static readonly BindableProperty ActionImageTappedCommandProperty = Property<ICommand?>(nameof(ActionImageTappedCommand), null);
    public static readonly BindableProperty ActionImageTintColorProperty = Property<Color?>(nameof(ActionImageTintColor), null);
    public static readonly BindableProperty FontFamilyProperty = Property<string?>(nameof(FontFamily), null);
    public static readonly BindableProperty ImageProperty = Property<ImageSource?>(nameof(Image), null);
    public static readonly BindableProperty ImageTintColorProperty = Property<Color?>(nameof(ImageTintColor), null);
    public static readonly BindableProperty TextColorProperty = Property(nameof(TextColor), Color.FromArgb("#DE000000"));
    public static readonly BindableProperty TextProperty = Property(nameof(Text), string.Empty);
    public static readonly BindableProperty FontSizeProperty = Property(nameof(FontSize), 14d);

    private readonly Border _container;
    private readonly MaterialIcon _image;
    private readonly MaterialIcon _actionImage;
    private readonly Label _label;
    private bool _handlingAction;

    public MaterialChip()
    {
        _image = new MaterialIcon { WidthRequest = 24, HeightRequest = 24, Margin = new Thickness(6, 0, -4, 0), IsVisible = false };
        _label = new Label { VerticalTextAlignment = TextAlignment.Center, LineBreakMode = LineBreakMode.NoWrap };
        _actionImage = new MaterialIcon { WidthRequest = 16, HeightRequest = 16, Margin = new Thickness(8, 0), IsVisible = false };
        _actionImage.GestureRecognizers.Add(new TapGestureRecognizer { Command = new Command(HandleActionImageTap) });

        var layout = new HorizontalStackLayout { Spacing = 0, HeightRequest = 32, Children = { _image, _label, _actionImage } };
        _container = new Border
        {
            Padding = 0,
            HeightRequest = 32,
            StrokeThickness = 0,
            StrokeShape = new RoundRectangle { CornerRadius = new CornerRadius(16) },
            BackgroundColor = Color.FromArgb("#E0E0E0"),
            HorizontalOptions = LayoutOptions.Start,
            VerticalOptions = LayoutOptions.Start,
            Content = layout
        };
        Content = _container;
        base.BackgroundColor = Colors.Transparent;
        Refresh();
    }

    public event EventHandler? ActionImageTapped;

    public new Color? BackgroundColor { get => Get<Color?>(BackgroundColorProperty); set => SetValue(BackgroundColorProperty, value); }
    public ImageSource? ActionImage { get => Get<ImageSource?>(ActionImageProperty); set => SetValue(ActionImageProperty, value); }
    public ICommand? ActionImageTappedCommand { get => Get<ICommand?>(ActionImageTappedCommandProperty); set => SetValue(ActionImageTappedCommandProperty, value); }
    public Color? ActionImageTintColor { get => Get<Color?>(ActionImageTintColorProperty); set => SetValue(ActionImageTintColorProperty, value); }
    public string? FontFamily { get => Get<string?>(FontFamilyProperty); set => SetValue(FontFamilyProperty, value); }
    public ImageSource? Image { get => Get<ImageSource?>(ImageProperty); set => SetValue(ImageProperty, value); }
    public Color? ImageTintColor { get => Get<Color?>(ImageTintColorProperty); set => SetValue(ImageTintColorProperty, value); }
    public string Text { get => Get<string>(TextProperty); set => SetValue(TextProperty, value); }
    public Color TextColor { get => Get<Color>(TextColorProperty); set => SetValue(TextColorProperty, value); }
    public double FontSize { get => Get<double>(FontSizeProperty); set => SetValue(FontSizeProperty, value); }

    protected override void OnPropertyChanged(string? propertyName = null)
    {
        base.OnPropertyChanged(propertyName);
        if (_container is not null)
        {
            Refresh();
        }
    }

    private static BindableProperty Property<T>(string name, T value) =>
        BindableProperty.Create(name, typeof(T), typeof(MaterialChip), value);

    private T Get<T>(BindableProperty property) => (T)GetValue(property);

    private void Refresh()
    {
        _container.BackgroundColor = BackgroundColor ?? Colors.Transparent;
        _image.Source = Image;
        _image.TintColor = ImageTintColor;
        _image.IsVisible = Image is not null;
        _actionImage.Source = ActionImage;
        _actionImage.TintColor = ActionImageTintColor;
        _actionImage.IsVisible = ActionImage is not null;
        _label.Text = Text;
        _label.TextColor = TextColor;
        _label.FontFamily = FontFamily;
        _label.FontSize = FontSize;
        _label.Margin = ActionImage is null ? new Thickness(12, 0) : new Thickness(12, 0, 0, 0);
    }

    private void HandleActionImageTap()
    {
        if (_handlingAction || !IsEnabled)
        {
            return;
        }
        _handlingAction = true;
        if (ActionImageTappedCommand?.CanExecute(null) == true)
        {
            ActionImageTappedCommand.Execute(null);
        }
        ActionImageTapped?.Invoke(this, EventArgs.Empty);
        _handlingAction = false;
    }
}
