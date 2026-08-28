using System.Collections;

namespace MAUI.Material;

/// <summary>A mutually exclusive row of Material button choices.</summary>
public class MaterialSegmentedButton : ContentView
{
    public static readonly BindableProperty ChoicesProperty = BindableProperty.Create(
        nameof(Choices), typeof(IList), typeof(MaterialSegmentedButton), propertyChanged: OnChoicesChanged);
    public static readonly BindableProperty SelectedIndexProperty = BindableProperty.Create(
        nameof(SelectedIndex), typeof(int), typeof(MaterialSegmentedButton), -1,
        BindingMode.TwoWay, propertyChanged: OnSelectedIndexChanged);

    private readonly Grid _layout = new() { ColumnSpacing = 0 };

    public MaterialSegmentedButton() => Content = _layout;

    public event EventHandler<SelectedIndexChangedEventArgs>? SelectedIndexChanged;
    public IList? Choices { get => (IList?)GetValue(ChoicesProperty); set => SetValue(ChoicesProperty, value); }
    public int SelectedIndex { get => (int)GetValue(SelectedIndexProperty); set => SetValue(SelectedIndexProperty, value); }
    public object? SelectedItem => SelectedIndex >= 0 && SelectedIndex < Choices?.Count ? Choices[SelectedIndex] : null;

    private static void OnChoicesChanged(BindableObject bindable, object oldValue, object newValue) => ((MaterialSegmentedButton)bindable).Build();

    private static void OnSelectedIndexChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var control = (MaterialSegmentedButton)bindable;
        control.RefreshSelection();
        control.SelectedIndexChanged?.Invoke(control, new SelectedIndexChangedEventArgs((int)newValue));
    }

    private void Build()
    {
        _layout.Children.Clear();
        _layout.ColumnDefinitions.Clear();
        if (Choices is null) return;
        for (var index = 0; index < Choices.Count; index++)
        {
            _layout.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            var captured = index;
            var button = new MaterialButton
            {
                Text = Choices[index]?.ToString(),
                ButtonType = MaterialButtonType.Outlined,
                CornerRadius = index == 0 || index == Choices.Count - 1 ? 20 : 0,
                HorizontalOptions = LayoutOptions.Fill
            };
            button.Clicked += (_, _) => SelectedIndex = captured;
            Grid.SetColumn(button, index);
            _layout.Children.Add(button);
        }
        RefreshSelection();
    }

    private void RefreshSelection()
    {
        for (var index = 0; index < _layout.Children.Count; index++)
        {
            if (_layout.Children[index] is not MaterialButton button) continue;
            button.ButtonType = index == SelectedIndex ? MaterialButtonType.Elevated : MaterialButtonType.Outlined;
        }
    }
}
