using Microsoft.Maui.Controls;

namespace MAUI.Material;

/// <summary>A selection group that allows one choice at a time.</summary>
public class MaterialRadioButtonGroup : BaseMaterialSelectionControlGroup
{
    public static readonly BindableProperty SelectedIndexChangedCommandProperty = BindableProperty.Create(
        nameof(SelectedIndexChangedCommand), typeof(Command<int>), typeof(MaterialRadioButtonGroup));
    public static readonly BindableProperty SelectedIndexProperty = BindableProperty.Create(
        nameof(SelectedIndex), typeof(int), typeof(MaterialRadioButtonGroup), -1, BindingMode.TwoWay,
        propertyChanged: static (b, _, _) => ((MaterialRadioButtonGroup)b).ApplySelectedIndex(true));

    private bool _synchronizing;

    public MaterialRadioButtonGroup() { }
    public MaterialRadioButtonGroup(IList<string> choices) : base(choices) { }

    public event EventHandler<SelectedIndexChangedEventArgs>? SelectedIndexChanged;

    public int SelectedIndex { get => (int)GetValue(SelectedIndexProperty); set => SetValue(SelectedIndexProperty, value); }
    public Command<int>? SelectedIndexChangedCommand { get => (Command<int>?)GetValue(SelectedIndexChangedCommandProperty); set => SetValue(SelectedIndexChangedCommandProperty, value); }

    protected override void CreateChoices()
    {
        SelectionList.Clear();
        if (Choices is null)
        {
            return;
        }

        _synchronizing = true;
        for (var index = 0; index < Choices.Count; index++)
        {
            var capturedIndex = index;
            var radio = new MaterialRadioButton
            {
                Text = Choices[index],
                FontFamily = FontFamily,
                FontSize = FontSize,
                HorizontalSpacing = HorizontalSpacing,
                SelectedColor = SelectedColor,
                UnselectedColor = UnselectedColor,
                TextColor = TextColor,
                Margin = new Thickness(0, 0, 0, VerticalSpacing),
                IsSelected = index == SelectedIndex
            };
            radio.SelectedChanged += (_, args) => RadioSelected(capturedIndex, radio, args.IsSelected);
            SelectionList.Add(radio);
        }
        _synchronizing = false;
    }

    private void RadioSelected(int index, MaterialRadioButton radio, bool isSelected)
    {
        if (_synchronizing)
        {
            return;
        }

        if (isSelected)
        {
            SelectedIndex = index;
        }
        else if (SelectedIndex == index)
        {
            _synchronizing = true;
            radio.IsSelected = true;
            _synchronizing = false;
        }
    }

    private void ApplySelectedIndex(bool notify)
    {
        if (SelectionList is null)
        {
            return;
        }

        _synchronizing = true;
        for (var i = 0; i < SelectionList.Count; i++)
        {
            if (SelectionList[i] is MaterialRadioButton radio)
            {
                radio.IsSelected = i == SelectedIndex;
            }
        }
        _synchronizing = false;

        if (notify)
        {
            SelectedIndexChangedCommand?.Execute(SelectedIndex);
            SelectedIndexChanged?.Invoke(this, new SelectedIndexChangedEventArgs(SelectedIndex));
        }
    }
}
