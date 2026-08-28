using MAUI.Material.Resources;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;

namespace MAUI.Material;

/// <summary>A nullable Material date input with floating label, helper, and error states.</summary>
public class MaterialDateField : ContentView
{
    public static readonly BindableProperty AlwaysShowUnderlineProperty = Property(nameof(AlwaysShowUnderline), false);
    public static readonly BindableProperty ErrorColorProperty = Property(nameof(ErrorColor), Color.FromArgb("#B00020"));
    public static readonly BindableProperty ErrorTextProperty = Property<string?>(nameof(ErrorText), null);
    public static readonly BindableProperty FloatingPlaceholderColorProperty = Property(nameof(FloatingPlaceholderColor), Color.FromArgb("#99000000"));
    public static readonly BindableProperty FloatingPlaceholderEnabledProperty = Property(nameof(FloatingPlaceholderEnabled), true);
    public static readonly BindableProperty FloatingPlaceholderFontSizeProperty = Property(nameof(FloatingPlaceholderFontSize), 12d);
    public static readonly BindableProperty FocusCommandProperty = Property<Command<bool>?>(nameof(FocusCommand), null);
    public static readonly BindableProperty HasErrorProperty = Property(nameof(HasError), false);
    public static readonly BindableProperty HelperTextColorProperty = Property(nameof(HelperTextColor), Color.FromArgb("#99000000"));
    public static readonly BindableProperty HelperTextFontFamilyProperty = Property<string?>(nameof(HelperTextFontFamily), null);
    public static readonly BindableProperty HelperTextProperty = Property(nameof(HelperText), string.Empty);
    public static readonly BindableProperty HorizontalPaddingProperty = Property(nameof(HorizontalPadding), new MaterialHorizontalThickness(12));
    public static readonly BindableProperty LeadingIconProperty = Property<ImageSource?>(nameof(LeadingIcon), null);
    public static readonly BindableProperty LeadingIconTintColorProperty = Property(nameof(LeadingIconTintColor), Color.FromArgb("#99000000"));
    public static readonly BindableProperty PlaceholderColorProperty = Property(nameof(PlaceholderColor), Color.FromArgb("#99000000"));
    public static readonly BindableProperty PlaceholderFontFamilyProperty = Property<string?>(nameof(PlaceholderFontFamily), null);
    public static readonly BindableProperty PlaceholderProperty = Property(nameof(Placeholder), string.Empty);
    public static readonly BindableProperty ShouldAnimateUnderlineProperty = Property(nameof(ShouldAnimateUnderline), true);
    public static readonly BindableProperty DateChangeCommandProperty = Property<Command<DateTime?>?>(nameof(DateChangeCommand), null);
    public static readonly BindableProperty TextColorProperty = Property(nameof(TextColor), Color.FromArgb("#D0000000"));
    public static readonly BindableProperty TextFontFamilyProperty = Property<string?>(nameof(TextFontFamily), null);
    public static readonly BindableProperty TextFontSizeProperty = Property(nameof(TextFontSize), 16d);
    public static readonly BindableProperty DateProperty = Property<DateTime?>(nameof(Date), null, BindingMode.TwoWay);
    public static readonly BindableProperty TintColorProperty = Property(nameof(TintColor), Color.FromArgb("#6200EE"));
    public static readonly BindableProperty ClearIconProperty = Property<ImageSource?>(nameof(ClearIcon), null);
    public static readonly BindableProperty ErrorIconProperty = Property<ImageSource?>(nameof(ErrorIcon), null);
    public static readonly BindableProperty DropDrownArrowIconProperty = Property<ImageSource?>(nameof(DropDrownArrowIcon), null);
    public static readonly BindableProperty UnderlineColorProperty = Property(nameof(UnderlineColor), Color.FromArgb("#99000000"));
    public new static readonly BindableProperty BackgroundColorProperty = Property(nameof(BackgroundColor), Color.FromArgb("#DCDCDC"));
    public static readonly BindableProperty FormatProperty = Property(nameof(Format), "d");

    private readonly Border _surface;
    private readonly MaterialDatePicker _picker;
    private readonly MaterialIcon _leadingIcon;
    private readonly MaterialLabel _placeholder;
    private readonly MaterialLabel _clear;
    private readonly MaterialLabel _dropdown;
    private readonly BoxView _underline;
    private readonly MaterialLabel _helper;
    private bool _focused;
    private DateTime? _lastDate;

    public MaterialDateField()
    {
        _leadingIcon = new MaterialIcon { WidthRequest = 24, HeightRequest = 24, VerticalOptions = LayoutOptions.Center, IsVisible = false };
        _placeholder = new MaterialLabel { TypeScale = MaterialTypeScale.Body2, VerticalOptions = LayoutOptions.Center, InputTransparent = true };
        _picker = new MaterialDatePicker { BackgroundColor = Colors.Transparent, VerticalOptions = LayoutOptions.End, HeightRequest = 48 };
        _clear = new MaterialLabel { Text = "×", FontSize = 24, WidthRequest = 32, HorizontalTextAlignment = TextAlignment.Center, VerticalTextAlignment = TextAlignment.Center };
        _dropdown = new MaterialLabel { Text = "▾", FontSize = 20, WidthRequest = 24, HorizontalTextAlignment = TextAlignment.Center, VerticalTextAlignment = TextAlignment.Center };
        _underline = new BoxView { HeightRequest = 1, VerticalOptions = LayoutOptions.End, HorizontalOptions = LayoutOptions.Fill };

        var input = new Grid
        {
            HeightRequest = 56,
            ColumnDefinitions =
            {
                new ColumnDefinition(GridLength.Auto),
                new ColumnDefinition(GridLength.Star),
                new ColumnDefinition(GridLength.Auto),
                new ColumnDefinition(GridLength.Auto)
            }
        };
        input.Children.Add(_leadingIcon);
        Grid.SetColumn(_picker, 1);
        input.Children.Add(_picker);
        Grid.SetColumn(_placeholder, 1);
        input.Children.Add(_placeholder);
        Grid.SetColumn(_clear, 2);
        input.Children.Add(_clear);
        Grid.SetColumn(_dropdown, 3);
        input.Children.Add(_dropdown);
        Grid.SetColumnSpan(_underline, 4);
        input.Children.Add(_underline);

        _surface = new Border
        {
            Padding = 0,
            StrokeThickness = 0,
            StrokeShape = new RoundRectangle { CornerRadius = new CornerRadius(4, 4, 0, 0) },
            Content = input
        };
        _helper = new MaterialLabel { TypeScale = MaterialTypeScale.Caption, Margin = new Thickness(12, 4, 12, 0) };
        Content = new VerticalStackLayout { Spacing = 0, Children = { _surface, _helper } };

        _picker.DateSelected += PickerDateSelected;
        _picker.Focused += PickerFocused;
        _picker.Unfocused += PickerUnfocused;
        _clear.GestureRecognizers.Add(new TapGestureRecognizer { Command = new Command(() => Date = null) });
        GestureRecognizers.Add(new TapGestureRecognizer { Command = new Command(() => _picker.Focus()) });

        SetDynamicResource(TintColorProperty, MaterialConstants.Color.Secondary);
        SetDynamicResource(ErrorColorProperty, MaterialConstants.Color.Error);
        SetDynamicResource(TextColorProperty, MaterialConstants.Color.OnSurface);
        Refresh();
    }

    public new event EventHandler<FocusEventArgs>? Focused;
    public new event EventHandler<FocusEventArgs>? Unfocused;
    public event EventHandler<NullableDateChangedEventArgs>? DateChanged;

    public bool AlwaysShowUnderline { get => Get<bool>(AlwaysShowUnderlineProperty); set => SetValue(AlwaysShowUnderlineProperty, value); }
    public string Format { get => Get<string>(FormatProperty); set => SetValue(FormatProperty, value); }
    public ImageSource? ClearIcon { get => Get<ImageSource?>(ClearIconProperty); set => SetValue(ClearIconProperty, value); }
    public ImageSource? ErrorIcon { get => Get<ImageSource?>(ErrorIconProperty); set => SetValue(ErrorIconProperty, value); }
    public ImageSource? DropDrownArrowIcon { get => Get<ImageSource?>(DropDrownArrowIconProperty); set => SetValue(DropDrownArrowIconProperty, value); }
    public Color ErrorColor { get => Get<Color>(ErrorColorProperty); set => SetValue(ErrorColorProperty, value); }
    public string? ErrorText { get => Get<string?>(ErrorTextProperty); set => SetValue(ErrorTextProperty, value); }
    public Color FloatingPlaceholderColor { get => Get<Color>(FloatingPlaceholderColorProperty); set => SetValue(FloatingPlaceholderColorProperty, value); }
    public bool FloatingPlaceholderEnabled { get => Get<bool>(FloatingPlaceholderEnabledProperty); set => SetValue(FloatingPlaceholderEnabledProperty, value); }
    public double FloatingPlaceholderFontSize { get => Get<double>(FloatingPlaceholderFontSizeProperty); set => SetValue(FloatingPlaceholderFontSizeProperty, value); }
    public Command<bool>? FocusCommand { get => Get<Command<bool>?>(FocusCommandProperty); set => SetValue(FocusCommandProperty, value); }
    public bool HasError { get => Get<bool>(HasErrorProperty); set => SetValue(HasErrorProperty, value); }
    public string HelperText { get => Get<string>(HelperTextProperty); set => SetValue(HelperTextProperty, value); }
    public Color HelperTextColor { get => Get<Color>(HelperTextColorProperty); set => SetValue(HelperTextColorProperty, value); }
    public string? HelperTextFontFamily { get => Get<string?>(HelperTextFontFamilyProperty); set => SetValue(HelperTextFontFamilyProperty, value); }
    public MaterialHorizontalThickness HorizontalPadding { get => Get<MaterialHorizontalThickness>(HorizontalPaddingProperty); set => SetValue(HorizontalPaddingProperty, value); }
    public ImageSource? LeadingIcon { get => Get<ImageSource?>(LeadingIconProperty); set => SetValue(LeadingIconProperty, value); }
    public Color LeadingIconTintColor { get => Get<Color>(LeadingIconTintColorProperty); set => SetValue(LeadingIconTintColorProperty, value); }
    public string Placeholder { get => Get<string>(PlaceholderProperty); set => SetValue(PlaceholderProperty, value); }
    public Color PlaceholderColor { get => Get<Color>(PlaceholderColorProperty); set => SetValue(PlaceholderColorProperty, value); }
    public string? PlaceholderFontFamily { get => Get<string?>(PlaceholderFontFamilyProperty); set => SetValue(PlaceholderFontFamilyProperty, value); }
    public bool ShouldAnimateUnderline { get => Get<bool>(ShouldAnimateUnderlineProperty); set => SetValue(ShouldAnimateUnderlineProperty, value); }
    public DateTime? Date { get => Get<DateTime?>(DateProperty); set => SetValue(DateProperty, value); }
    public Command<DateTime?>? DateChangeCommand { get => Get<Command<DateTime?>?>(DateChangeCommandProperty); set => SetValue(DateChangeCommandProperty, value); }
    public Color TextColor { get => Get<Color>(TextColorProperty); set => SetValue(TextColorProperty, value); }
    public string? TextFontFamily { get => Get<string?>(TextFontFamilyProperty); set => SetValue(TextFontFamilyProperty, value); }
    public double TextFontSize { get => Get<double>(TextFontSizeProperty); set => SetValue(TextFontSizeProperty, value); }
    public Color TintColor { get => Get<Color>(TintColorProperty); set => SetValue(TintColorProperty, value); }
    public Color UnderlineColor { get => Get<Color>(UnderlineColorProperty); set => SetValue(UnderlineColorProperty, value); }
    public new Color BackgroundColor { get => Get<Color>(BackgroundColorProperty); set => SetValue(BackgroundColorProperty, value); }
    public string? SmallText => HasError ? ErrorText : HelperText;
    public bool IsHelperVisible => IsEnabled && !string.IsNullOrEmpty(SmallText);

    protected override void OnPropertyChanged(string? propertyName = null)
    {
        base.OnPropertyChanged(propertyName);
        if (_picker is not null)
        {
            if (propertyName == nameof(Date) && Date != _lastDate)
            {
                var oldDate = _lastDate;
                _lastDate = Date;
                if (Date is { } date)
                {
                    _picker.Date = date;
                }
                DateChangeCommand?.Execute(Date);
                DateChanged?.Invoke(this, new NullableDateChangedEventArgs(oldDate, Date));
            }
            Refresh();
        }
    }

    private static BindableProperty Property<T>(string name, T value, BindingMode mode = BindingMode.OneWay) =>
        BindableProperty.Create(name, typeof(T), typeof(MaterialDateField), value, mode);
    private T Get<T>(BindableProperty property) => (T)GetValue(property);

    private void Refresh()
    {
        _surface.BackgroundColor = BackgroundColor;
        _surface.Padding = new Thickness(HorizontalPadding.Left, 0, HorizontalPadding.Right, 0);
        _picker.Format = Format;
        _picker.TextColor = Date is null ? Colors.Transparent : TextColor;
        _picker.FontFamily = TextFontFamily;
        _picker.FontSize = TextFontSize;
        _picker.IsEnabled = IsEnabled;
        _leadingIcon.Source = LeadingIcon;
        _leadingIcon.TintColor = LeadingIconTintColor;
        _leadingIcon.IsVisible = LeadingIcon is not null;
        _placeholder.Text = Placeholder;
        _placeholder.FontFamily = PlaceholderFontFamily;
        _placeholder.FontSize = Date is not null || _focused ? (FloatingPlaceholderFontSize > 0 ? FloatingPlaceholderFontSize : 12) : TextFontSize;
        _placeholder.TextColor = HasError ? ErrorColor : (_focused ? TintColor : (Date is not null ? FloatingPlaceholderColor : PlaceholderColor));
        _placeholder.TranslationY = Date is not null || _focused ? -14 : 0;
        _placeholder.IsVisible = FloatingPlaceholderEnabled || Date is null;
        _clear.IsVisible = Date is not null;
        _clear.TextColor = TextColor;
        _dropdown.TextColor = HasError ? ErrorColor : TintColor;
        _underline.Color = HasError ? ErrorColor : (_focused || AlwaysShowUnderline || Date is not null ? TintColor : UnderlineColor);
        _underline.HeightRequest = _focused || HasError ? 2 : 1;
        _helper.Text = SmallText;
        _helper.TextColor = HasError ? ErrorColor : HelperTextColor;
        _helper.FontFamily = HelperTextFontFamily;
        _helper.IsVisible = IsHelperVisible;
        Opacity = IsEnabled ? 1 : 0.33;
    }

    private void PickerDateSelected(object? sender, DateChangedEventArgs e) => Date = e.NewDate;
    private void PickerFocused(object? sender, FocusEventArgs e)
    {
        _focused = true;
        FocusCommand?.Execute(true);
        Focused?.Invoke(this, e);
        Refresh();
    }
    private void PickerUnfocused(object? sender, FocusEventArgs e)
    {
        _focused = false;
        FocusCommand?.Execute(false);
        Unfocused?.Invoke(this, e);
        Refresh();
    }
}
