namespace MAUI.Material;

public sealed class SelectedChangedEventArgs(bool isSelected) : EventArgs
{
    public bool IsSelected { get; } = isSelected;
}
