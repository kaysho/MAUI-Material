using System.Collections;
using MAUI.Material.Resources;

namespace MAUI.Material;

/// <summary>A Material tab strip with an animated selection indicator.</summary>
public class MaterialTabs : ContentView
{
    public static readonly BindableProperty ItemsProperty = BindableProperty.Create(nameof(Items), typeof(IList), typeof(MaterialTabs), propertyChanged: OnItemsChanged);
    public static readonly BindableProperty SelectedIndexProperty = BindableProperty.Create(nameof(SelectedIndex), typeof(int), typeof(MaterialTabs), 0, BindingMode.TwoWay, propertyChanged: OnSelectedIndexChanged);

    private readonly Grid _layout = new() { RowDefinitions = { new RowDefinition(GridLength.Auto), new RowDefinition(2) }, ColumnSpacing = 0 };
    private readonly BoxView _indicator = new() { HeightRequest = 2 };

    public MaterialTabs()
    {
        _indicator.SetDynamicResource(BoxView.ColorProperty, MaterialConstants.Color.Secondary);
        Grid.SetRow(_indicator, 1);
        _layout.Children.Add(_indicator);
        Content = _layout;
        SizeChanged += (_, _) => PositionIndicator(false);
    }

    public event EventHandler<SelectedIndexChangedEventArgs>? SelectedIndexChanged;
    public IList? Items { get => (IList?)GetValue(ItemsProperty); set => SetValue(ItemsProperty, value); }
    public int SelectedIndex { get => (int)GetValue(SelectedIndexProperty); set => SetValue(SelectedIndexProperty, value); }
    public object? SelectedItem => SelectedIndex >= 0 && SelectedIndex < Items?.Count ? Items[SelectedIndex] : null;

    private static void OnItemsChanged(BindableObject bindable, object oldValue, object newValue) => ((MaterialTabs)bindable).Build();
    private static void OnSelectedIndexChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var tabs = (MaterialTabs)bindable;
        tabs.RefreshLabels();
        tabs.PositionIndicator(true);
        tabs.SelectedIndexChanged?.Invoke(tabs, new SelectedIndexChangedEventArgs((int)newValue));
    }

    private void Build()
    {
        foreach (var child in _layout.Children.Where(child => child != _indicator).ToArray()) _layout.Children.Remove(child);
        _layout.ColumnDefinitions.Clear();
        if (Items is null) return;
        for (var index = 0; index < Items.Count; index++)
        {
            _layout.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            var captured = index;
            var label = new MaterialLabel
            {
                Text = Items[index]?.ToString(), TypeScale = MaterialTypeScale.Button,
                Padding = new Thickness(12), HorizontalTextAlignment = TextAlignment.Center
            };
            var tap = new TapGestureRecognizer();
            tap.Tapped += (_, _) => SelectedIndex = captured;
            label.GestureRecognizers.Add(tap);
            Grid.SetColumn(label, index);
            _layout.Children.Add(label);
        }
        Grid.SetColumnSpan(_indicator, Math.Max(Items.Count, 1));
        RefreshLabels();
        PositionIndicator(false);
    }

    private void RefreshLabels()
    {
        var labels = _layout.Children.OfType<MaterialLabel>().ToArray();
        for (var index = 0; index < labels.Length; index++) labels[index].Opacity = index == SelectedIndex ? 1 : .6;
    }

    private async void PositionIndicator(bool animate)
    {
        var count = Items?.Count ?? 0;
        if (count == 0 || Width <= 0) return;
        var tabWidth = Width / count;
        _indicator.WidthRequest = tabWidth;
        _indicator.HorizontalOptions = LayoutOptions.Start;
        var x = tabWidth * Math.Clamp(SelectedIndex, 0, count - 1);
        if (animate) await _indicator.TranslateToAsync(x, 0, 180, Easing.CubicOut); else _indicator.TranslationX = x;
    }
}
