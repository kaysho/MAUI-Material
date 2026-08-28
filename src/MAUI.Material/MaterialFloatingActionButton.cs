namespace MAUI.Material;

/// <summary>A circular Material action button intended for the primary screen action.</summary>
public class MaterialFloatingActionButton : MaterialIconButton
{
    public static readonly BindableProperty IsMiniProperty = BindableProperty.Create(
        nameof(IsMini), typeof(bool), typeof(MaterialFloatingActionButton), false,
        propertyChanged: static (bindable, _, _) => ((MaterialFloatingActionButton)bindable).UpdateSize());

    public MaterialFloatingActionButton()
    {
        ButtonType = MaterialButtonType.Elevated;
        Elevation = new MaterialElevation(6, 12);
        BorderWidth = 0;
        base.BackgroundColor = Colors.Transparent;
        UpdateSize();
    }

    public bool IsMini { get => (bool)GetValue(IsMiniProperty); set => SetValue(IsMiniProperty, value); }

    private void UpdateSize()
    {
        var size = IsMini ? 40 : 56;
        WidthRequest = size;
        HeightRequest = size;
        CornerRadius = size / 2;
    }
}
