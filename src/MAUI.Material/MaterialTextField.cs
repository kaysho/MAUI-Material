using System.Collections;
using System.Windows.Input;
using MAUI.Material.Resources;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;

namespace MAUI.Material;

/// <summary>A filled Material text field with floating label, helper, error, and choice states.</summary>
public class MaterialTextField : ContentView
{
    public static readonly BindableProperty AlwaysShowUnderlineProperty = Create(nameof(AlwaysShowUnderline), false);
    public static readonly BindableProperty CardBackgroundColorProperty = Create(nameof(CardBackgroundColor), Color.FromArgb("#DCDCDC"));
    public static readonly BindableProperty ChoiceSelectedCommandProperty = Create<ICommand?>(nameof(ChoiceSelectedCommand), null);
    public static readonly BindableProperty ChoicesProperty = Create<IList?>(nameof(Choices), null);
    public static readonly BindableProperty SelectedChoiceProperty = Create<object?>(nameof(SelectedChoice), null, BindingMode.TwoWay);
    public static readonly BindableProperty ErrorColorProperty = Create(nameof(ErrorColor), Color.FromArgb("#B00020"));
    public static readonly BindableProperty ErrorTextProperty = Create<string?>(nameof(ErrorText), null);
    public static readonly BindableProperty FloatingPlaceholderColorProperty = Create(nameof(FloatingPlaceholderColor), Color.FromArgb("#99000000"));
    public static readonly BindableProperty FloatingPlaceholderEnabledProperty = Create(nameof(FloatingPlaceholderEnabled), true);
    public static readonly BindableProperty FloatingPlaceholderFontSizeProperty = Create(nameof(FloatingPlaceholderFontSize), 12d);
    public static readonly BindableProperty FocusCommandProperty = Create<Command<bool>?>(nameof(FocusCommand), null);
    public static readonly BindableProperty HasErrorProperty = Create(nameof(HasError), false);
    public static readonly BindableProperty HelperTextColorProperty = Create(nameof(HelperTextColor), Color.FromArgb("#99000000"));
    public static readonly BindableProperty HelperTextFontFamilyProperty = Create<string?>(nameof(HelperTextFontFamily), null);
    public static readonly BindableProperty HelperTextProperty = Create(nameof(HelperText), string.Empty);
    public static readonly BindableProperty HorizontalPaddingProperty = Create(nameof(HorizontalPadding), new MaterialHorizontalThickness(12));
    public static readonly BindableProperty InputTypeProperty = Create(nameof(InputType), MaterialTextFieldInputType.Default);
    public static readonly BindableProperty IsAutoCapitalizationEnabledProperty = Create(nameof(IsAutoCapitalizationEnabled), false);
    public static readonly BindableProperty IsTextAllCapsProperty = Create(nameof(IsTextAllCaps), false);
    public static readonly BindableProperty IsMaxLengthCounterVisibleProperty = Create(nameof(IsMaxLengthCounterVisible), true);
    public static readonly BindableProperty IsSpellCheckEnabledProperty = Create(nameof(IsSpellCheckEnabled), false);
    public static readonly BindableProperty IsTextPredictionEnabledProperty = Create(nameof(IsTextPredictionEnabled), false);
    public static readonly BindableProperty LeadingIconProperty = Create<ImageSource?>(nameof(LeadingIcon), null);
    public static readonly BindableProperty LeadingIconTintColorProperty = Create(nameof(LeadingIconTintColor), Color.FromArgb("#99000000"));
    public static readonly BindableProperty ErrorIconProperty = Create(nameof(ErrorIcon), "xf_error");
    public static readonly BindableProperty MaxLengthProperty = Create(nameof(MaxLength), 0);
    public static readonly BindableProperty PlaceholderColorProperty = Create(nameof(PlaceholderColor), Color.FromArgb("#99000000"));
    public static readonly BindableProperty PlaceholderFontFamilyProperty = Create<string?>(nameof(PlaceholderFontFamily), null);
    public static readonly BindableProperty PlaceholderProperty = Create(nameof(Placeholder), string.Empty);
    public static readonly BindableProperty ReturnCommandParameterProperty = Create<object?>(nameof(ReturnCommandParameter), null);
    public static readonly BindableProperty ReturnCommandProperty = Create<ICommand?>(nameof(ReturnCommand), null);
    public static readonly BindableProperty ReturnTypeProperty = Create(nameof(ReturnType), ReturnType.Default);
    public static readonly BindableProperty ShouldAnimateUnderlineProperty = Create(nameof(ShouldAnimateUnderline), true);
    public static readonly BindableProperty TextChangeCommandProperty = Create<Command<string>?>(nameof(TextChangeCommand), null);
    public static readonly BindableProperty TextColorProperty = Create(nameof(TextColor), Color.FromArgb("#D0000000"));
    public static readonly BindableProperty TextFontFamilyProperty = Create<string?>(nameof(TextFontFamily), null);
    public static readonly BindableProperty TextFontSizeProperty = Create(nameof(TextFontSize), 16d);
    public static readonly BindableProperty TextProperty = Create(nameof(Text), string.Empty, BindingMode.TwoWay);
    public static readonly BindableProperty TintColorProperty = Create(nameof(TintColor), Color.FromArgb("#6200EE"));
    public static readonly BindableProperty UnderlineColorProperty = Create(nameof(UnderlineColor), Color.FromArgb("#99000000"));
    public static readonly BindableProperty PlaceholderLineBreakModeProperty = Create(nameof(PlaceholderLineBreakMode), LineBreakMode.WordWrap);

    private readonly Border _surface;
    private readonly MaterialBorderlessEntry _entry;
    private readonly Picker _picker;
    private readonly Image _leadingIcon;
    private readonly MaterialLabel _floatingLabel;
    private readonly BoxView _underline;
    private readonly MaterialLabel _supportingText;
    private readonly MaterialLabel _counter;
    private bool _entryHasFocus;

    public MaterialTextField()
    {
        _leadingIcon = new Image { WidthRequest = 24, HeightRequest = 24, VerticalOptions = LayoutOptions.Center, IsVisible = false };
        _floatingLabel = new MaterialLabel
        {
            TypeScale = MaterialTypeScale.Caption,
            Margin = new Thickness(0, 3, 0, 0),
            IsVisible = false,
            InputTransparent = true
        };
        _entry = new MaterialBorderlessEntry
        {
            BackgroundColor = Colors.Transparent,
            Margin = 0,
            VerticalOptions = LayoutOptions.End,
            HeightRequest = 48
        };
        _picker = new Picker
        {
            BackgroundColor = Colors.Transparent,
            Margin = 0,
            VerticalOptions = LayoutOptions.End,
            HeightRequest = 48,
            IsVisible = false
        };
        _underline = new BoxView { HeightRequest = 1, VerticalOptions = LayoutOptions.End, HorizontalOptions = LayoutOptions.Fill };

        var inputGrid = new Grid
        {
            HeightRequest = 56,
            RowSpacing = 0,
            ColumnDefinitions =
            {
                new ColumnDefinition(GridLength.Auto),
                new ColumnDefinition(GridLength.Star)
            }
        };
        inputGrid.Children.Add(_leadingIcon);
        var textGrid = new Grid { RowSpacing = 0, Children = { _entry, _picker, _floatingLabel, _underline } };
        Grid.SetColumn(textGrid, 1);
        inputGrid.Children.Add(textGrid);

        _surface = new Border
        {
            Padding = 0,
            StrokeThickness = 0,
            StrokeShape = new RoundRectangle { CornerRadius = new CornerRadius(4, 4, 0, 0) },
            Content = inputGrid
        };
        _supportingText = new MaterialLabel { TypeScale = MaterialTypeScale.Caption };
        _counter = new MaterialLabel { TypeScale = MaterialTypeScale.Caption, HorizontalOptions = LayoutOptions.End };
        var supportGrid = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition(GridLength.Star),
                new ColumnDefinition(GridLength.Auto)
            },
            Margin = new Thickness(12, 4, 12, 0),
            Children = { _supportingText }
        };
        Grid.SetColumn(_counter, 1);
        supportGrid.Children.Add(_counter);
        Content = new VerticalStackLayout { Spacing = 0, Children = { _surface, supportGrid } };

        _entry.TextChanged += EntryTextChanged;
        _entry.Focused += EntryFocused;
        _entry.Unfocused += EntryUnfocused;
        _entry.Completed += EntryCompleted;
        _picker.SelectedIndexChanged += PickerSelectedIndexChanged;

        SetDynamicResource(TintColorProperty, MaterialConstants.Color.Secondary);
        SetDynamicResource(ErrorColorProperty, MaterialConstants.Color.Error);
        SetDynamicResource(TextColorProperty, MaterialConstants.Color.OnSurface);
        SetDynamicResource(TextFontFamilyProperty, MaterialConstants.FontFamily.Body1);
        Refresh();
    }

    public event EventHandler<SelectedItemChangedEventArgs>? ChoiceSelected;
    public new event EventHandler<FocusEventArgs>? Focused;
    public new event EventHandler<FocusEventArgs>? Unfocused;
    public event EventHandler<TextChangedEventArgs>? TextChanged;
    public event EventHandler? Completed;

    public bool AlwaysShowUnderline { get => Get<bool>(AlwaysShowUnderlineProperty); set => SetValue(AlwaysShowUnderlineProperty, value); }
    public Color CardBackgroundColor { get => Get<Color>(CardBackgroundColorProperty); set => SetValue(CardBackgroundColorProperty, value); }
    public ICommand? ChoiceSelectedCommand { get => Get<ICommand?>(ChoiceSelectedCommandProperty); set => SetValue(ChoiceSelectedCommandProperty, value); }
    public IList? Choices { get => Get<IList?>(ChoicesProperty); set => SetValue(ChoicesProperty, value); }
    public object? SelectedChoice { get => Get<object?>(SelectedChoiceProperty); set => SetValue(SelectedChoiceProperty, value); }
    public Color ErrorColor { get => Get<Color>(ErrorColorProperty); set => SetValue(ErrorColorProperty, value); }
    public string? ErrorText { get => Get<string?>(ErrorTextProperty); set => SetValue(ErrorTextProperty, value); }
    public Color FloatingPlaceholderColor { get => Get<Color>(FloatingPlaceholderColorProperty); set => SetValue(FloatingPlaceholderColorProperty, value); }
    public bool FloatingPlaceholderEnabled { get => Get<bool>(FloatingPlaceholderEnabledProperty); set => SetValue(FloatingPlaceholderEnabledProperty, value); }
    public double FloatingPlaceholderFontSize { get => Get<double>(FloatingPlaceholderFontSizeProperty); set => SetValue(FloatingPlaceholderFontSizeProperty, value); }
    public Command<bool>? FocusCommand { get => Get<Command<bool>?>(FocusCommandProperty); set => SetValue(FocusCommandProperty, value); }
    public bool HasError { get => Get<bool>(HasErrorProperty); set => SetValue(HasErrorProperty, value); }
    public Color HelperTextColor { get => Get<Color>(HelperTextColorProperty); set => SetValue(HelperTextColorProperty, value); }
    public string? HelperTextFontFamily { get => Get<string?>(HelperTextFontFamilyProperty); set => SetValue(HelperTextFontFamilyProperty, value); }
    public string HelperText { get => Get<string>(HelperTextProperty); set => SetValue(HelperTextProperty, value); }
    public MaterialHorizontalThickness HorizontalPadding { get => Get<MaterialHorizontalThickness>(HorizontalPaddingProperty); set => SetValue(HorizontalPaddingProperty, value); }
    public MaterialTextFieldInputType InputType { get => Get<MaterialTextFieldInputType>(InputTypeProperty); set => SetValue(InputTypeProperty, value); }
    public bool IsAutoCapitalizationEnabled { get => Get<bool>(IsAutoCapitalizationEnabledProperty); set => SetValue(IsAutoCapitalizationEnabledProperty, value); }
    public bool IsTextAllCaps { get => Get<bool>(IsTextAllCapsProperty); set => SetValue(IsTextAllCapsProperty, value); }
    public bool IsMaxLengthCounterVisible { get => Get<bool>(IsMaxLengthCounterVisibleProperty); set => SetValue(IsMaxLengthCounterVisibleProperty, value); }
    public bool IsSpellCheckEnabled { get => Get<bool>(IsSpellCheckEnabledProperty); set => SetValue(IsSpellCheckEnabledProperty, value); }
    public bool IsTextPredictionEnabled { get => Get<bool>(IsTextPredictionEnabledProperty); set => SetValue(IsTextPredictionEnabledProperty, value); }
    public ImageSource? LeadingIcon { get => Get<ImageSource?>(LeadingIconProperty); set => SetValue(LeadingIconProperty, value); }
    public Color LeadingIconTintColor { get => Get<Color>(LeadingIconTintColorProperty); set => SetValue(LeadingIconTintColorProperty, value); }
    public string ErrorIcon { get => Get<string>(ErrorIconProperty); set => SetValue(ErrorIconProperty, value); }
    public int MaxLength { get => Get<int>(MaxLengthProperty); set => SetValue(MaxLengthProperty, value); }
    public Color PlaceholderColor { get => Get<Color>(PlaceholderColorProperty); set => SetValue(PlaceholderColorProperty, value); }
    public string? PlaceholderFontFamily { get => Get<string?>(PlaceholderFontFamilyProperty); set => SetValue(PlaceholderFontFamilyProperty, value); }
    public string Placeholder { get => Get<string>(PlaceholderProperty); set => SetValue(PlaceholderProperty, value); }
    public object? ReturnCommandParameter { get => Get<object?>(ReturnCommandParameterProperty); set => SetValue(ReturnCommandParameterProperty, value); }
    public ICommand? ReturnCommand { get => Get<ICommand?>(ReturnCommandProperty); set => SetValue(ReturnCommandProperty, value); }
    public ReturnType ReturnType { get => Get<ReturnType>(ReturnTypeProperty); set => SetValue(ReturnTypeProperty, value); }
    public bool ShouldAnimateUnderline { get => Get<bool>(ShouldAnimateUnderlineProperty); set => SetValue(ShouldAnimateUnderlineProperty, value); }
    public Command<string>? TextChangeCommand { get => Get<Command<string>?>(TextChangeCommandProperty); set => SetValue(TextChangeCommandProperty, value); }
    public Color TextColor { get => Get<Color>(TextColorProperty); set => SetValue(TextColorProperty, value); }
    public string? TextFontFamily { get => Get<string?>(TextFontFamilyProperty); set => SetValue(TextFontFamilyProperty, value); }
    public double TextFontSize { get => Get<double>(TextFontSizeProperty); set => SetValue(TextFontSizeProperty, value); }
    public string Text { get => Get<string>(TextProperty); set => SetValue(TextProperty, value); }
    public Color TintColor { get => Get<Color>(TintColorProperty); set => SetValue(TintColorProperty, value); }
    public Color UnderlineColor { get => Get<Color>(UnderlineColorProperty); set => SetValue(UnderlineColorProperty, value); }
    public LineBreakMode PlaceholderLineBreakMode { get => Get<LineBreakMode>(PlaceholderLineBreakModeProperty); set => SetValue(PlaceholderLineBreakModeProperty, value); }

    protected override void OnPropertyChanged(string? propertyName = null)
    {
        base.OnPropertyChanged(propertyName);
        if (_entry is not null)
        {
            Refresh();
        }
    }

    private static BindableProperty Create<T>(string name, T value, BindingMode mode = BindingMode.OneWay) =>
        BindableProperty.Create(name, typeof(T), typeof(MaterialTextField), value, mode);

    private T Get<T>(BindableProperty property) => (T)GetValue(property);

    private void Refresh()
    {
        _surface.BackgroundColor = CardBackgroundColor;
        _surface.Padding = new Thickness(HorizontalPadding.Left, 0, HorizontalPadding.Right, 0);
        _entry.TextColor = TextColor;
        _entry.FontFamily = TextFontFamily;
        _entry.FontSize = TextFontSize;
        _entry.Placeholder = _entryHasFocus && FloatingPlaceholderEnabled ? null : Placeholder;
        _entry.PlaceholderColor = PlaceholderColor;
        _entry.IsSpellCheckEnabled = IsSpellCheckEnabled;
        _entry.IsTextPredictionEnabled = IsTextPredictionEnabled;
        _entry.ReturnType = ReturnType;
        _entry.MaxLength = MaxLength > 0 ? MaxLength : int.MaxValue;
        _entry.TextTransform = IsTextAllCaps ? TextTransform.Uppercase : TextTransform.None;
        _entry.IsReadOnly = InputType == MaterialTextFieldInputType.ReadOnly;
        _entry.IsPassword = InputType is MaterialTextFieldInputType.Password or MaterialTextFieldInputType.NumericPassword;
        _entry.Keyboard = InputType switch
        {
            MaterialTextFieldInputType.Chat => Keyboard.Chat,
            MaterialTextFieldInputType.Email => Keyboard.Email,
            MaterialTextFieldInputType.Numeric or MaterialTextFieldInputType.NumericPassword => Keyboard.Numeric,
            MaterialTextFieldInputType.Telephone => Keyboard.Telephone,
            MaterialTextFieldInputType.Url => Keyboard.Url,
            _ => Keyboard.Default
        };
        if (_entry.Text != Text)
        {
            _entry.Text = Text;
        }

        var choiceMode = InputType is MaterialTextFieldInputType.Choice or MaterialTextFieldInputType.SingleImmediateChoice;
        _entry.IsVisible = !choiceMode;
        _picker.IsVisible = choiceMode;
        _picker.Title = Placeholder;
        _picker.ItemsSource = Choices;
        _picker.SelectedItem = SelectedChoice;

        _leadingIcon.Source = LeadingIcon;
        _leadingIcon.IsVisible = LeadingIcon is not null;
        _floatingLabel.Text = Placeholder;
        _floatingLabel.FontSize = FloatingPlaceholderFontSize > 0 ? FloatingPlaceholderFontSize : 12;
        _floatingLabel.TextColor = HasError ? ErrorColor : (_entryHasFocus ? TintColor : FloatingPlaceholderColor);
        _floatingLabel.IsVisible = FloatingPlaceholderEnabled && (_entryHasFocus || !string.IsNullOrEmpty(Text) || SelectedChoice is not null);

        _underline.Color = HasError ? ErrorColor : (_entryHasFocus || AlwaysShowUnderline ? TintColor : UnderlineColor);
        _underline.HeightRequest = _entryHasFocus || HasError || AlwaysShowUnderline ? 2 : 1;
        _supportingText.Text = HasError ? ErrorText : HelperText;
        _supportingText.TextColor = HasError ? ErrorColor : HelperTextColor;
        _supportingText.FontFamily = HelperTextFontFamily;
        _supportingText.IsVisible = !string.IsNullOrEmpty(_supportingText.Text);
        _counter.Text = MaxLength > 0 && IsMaxLengthCounterVisible ? $"{Text?.Length ?? 0} / {MaxLength}" : string.Empty;
        _counter.TextColor = HasError ? ErrorColor : HelperTextColor;
        _counter.IsVisible = !string.IsNullOrEmpty(_counter.Text);
        Opacity = IsEnabled ? 1 : 0.38;
    }

    private void EntryTextChanged(object? sender, TextChangedEventArgs e)
    {
        var value = IsTextAllCaps ? e.NewTextValue?.ToUpperInvariant() : e.NewTextValue;
        if (Text != value)
        {
            Text = value ?? string.Empty;
        }
        TextChanged?.Invoke(this, e);
        TextChangeCommand?.Execute(Text);
        Refresh();
    }

    private void EntryFocused(object? sender, FocusEventArgs e)
    {
        _entryHasFocus = true;
        Focused?.Invoke(this, e);
        FocusCommand?.Execute(true);
        Refresh();
    }

    private void EntryUnfocused(object? sender, FocusEventArgs e)
    {
        _entryHasFocus = false;
        Unfocused?.Invoke(this, e);
        FocusCommand?.Execute(false);
        Refresh();
    }

    private void EntryCompleted(object? sender, EventArgs e)
    {
        Completed?.Invoke(this, EventArgs.Empty);
        if (ReturnCommand?.CanExecute(ReturnCommandParameter) == true)
        {
            ReturnCommand.Execute(ReturnCommandParameter);
        }
    }

    private void PickerSelectedIndexChanged(object? sender, EventArgs e)
    {
        SelectedChoice = _picker.SelectedItem;
        Text = SelectedChoice?.ToString() ?? string.Empty;
        ChoiceSelected?.Invoke(this, new SelectedItemChangedEventArgs(SelectedChoice, _picker.SelectedIndex));
        if (ChoiceSelectedCommand?.CanExecute(SelectedChoice) == true)
        {
            ChoiceSelectedCommand.Execute(SelectedChoice);
        }
        Refresh();
    }
}
