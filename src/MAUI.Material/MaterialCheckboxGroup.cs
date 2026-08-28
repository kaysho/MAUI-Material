using Microsoft.Maui.Controls;

namespace MAUI.Material;

/// <summary>A selection group that allows multiple choices.</summary>
public class MaterialCheckboxGroup : BaseMaterialSelectionControlGroup
{
    public static readonly BindableProperty SelectedIndicesProperty = BindableProperty.Create(
        nameof(SelectedIndices), typeof(IList<int>), typeof(MaterialCheckboxGroup), defaultValueCreator: _ => new List<int>(),
        defaultBindingMode: BindingMode.TwoWay,
        propertyChanged: static (b, _, _) => ((MaterialCheckboxGroup)b).ApplySelectedIndices(true));
    public static readonly BindableProperty SelectedIndicesChangedCommandProperty = BindableProperty.Create(
        nameof(SelectedIndicesChangedCommand), typeof(Command<int[]>), typeof(MaterialCheckboxGroup));

    private bool _synchronizing;

    public MaterialCheckboxGroup() { }
    public MaterialCheckboxGroup(IList<string> choices) : base(choices) { }

    public event EventHandler<SelectedIndicesChangedEventArgs>? SelectedIndicesChanged;

    public IList<int> SelectedIndices { get => (IList<int>)GetValue(SelectedIndicesProperty); set => SetValue(SelectedIndicesProperty, value); }
    public Command<int[]>? SelectedIndicesChangedCommand { get => (Command<int[]>?)GetValue(SelectedIndicesChangedCommandProperty); set => SetValue(SelectedIndicesChangedCommandProperty, value); }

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
            var checkbox = new MaterialCheckbox
            {
                Text = Choices[index],
                FontFamily = FontFamily,
                FontSize = FontSize,
                HorizontalSpacing = HorizontalSpacing,
                SelectedColor = SelectedColor,
                UnselectedColor = UnselectedColor,
                TextColor = TextColor,
                Margin = new Thickness(0, 0, 0, VerticalSpacing),
                IsSelected = SelectedIndices.Contains(index)
            };
            checkbox.SelectedChanged += (_, args) => CheckboxSelected(capturedIndex, args.IsSelected);
            SelectionList.Add(checkbox);
        }
        _synchronizing = false;
    }

    private void CheckboxSelected(int index, bool isSelected)
    {
        if (_synchronizing)
        {
            return;
        }

        if (isSelected && !SelectedIndices.Contains(index))
        {
            SelectedIndices.Add(index);
        }
        else if (!isSelected)
        {
            SelectedIndices.Remove(index);
        }
        NotifyChanged();
    }

    private void ApplySelectedIndices(bool notify)
    {
        if (SelectedIndices is null)
        {
            throw new InvalidOperationException($"{nameof(SelectedIndices)} cannot be null.");
        }

        _synchronizing = true;
        for (var i = 0; i < SelectionList.Count; i++)
        {
            if (SelectionList[i] is MaterialCheckbox checkbox)
            {
                checkbox.IsSelected = SelectedIndices.Contains(i);
            }
        }
        _synchronizing = false;
        if (notify)
        {
            NotifyChanged();
        }
    }

    private void NotifyChanged()
    {
        var indices = SelectedIndices.ToArray();
        SelectedIndicesChangedCommand?.Execute(indices);
        SelectedIndicesChanged?.Invoke(this, new SelectedIndicesChangedEventArgs(indices));
    }
}
