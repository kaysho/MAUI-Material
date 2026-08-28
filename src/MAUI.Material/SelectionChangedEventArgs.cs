namespace MAUI.Material;

public sealed class SelectedIndexChangedEventArgs(int index) : EventArgs
{
    public int Index { get; } = index;
}

public sealed class SelectedIndicesChangedEventArgs(IList<int> indices) : EventArgs
{
    public IList<int> Indices { get; } = indices;
}
