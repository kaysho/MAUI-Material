using Microsoft.Maui.Controls;

namespace MAUI.Material;

public sealed class MaterialMenuItem
{
    public string? Text { get; set; }
    public ImageSource? Image { get; set; }
    internal int Index { get; set; }
}

public sealed class MaterialMenuResult(int index, object? parameter)
{
    public int Index { get; } = index;
    public object? Parameter { get; } = parameter;
}

public sealed class MenuSelectedEventArgs(MaterialMenuResult result) : EventArgs
{
    public MaterialMenuResult Result { get; } = result;
}
