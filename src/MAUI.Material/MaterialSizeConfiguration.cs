namespace MAUI.Material;

/// <summary>Size overrides for commonly reused Material component tokens.</summary>
public sealed class MaterialSizeConfiguration
{
    public double ButtonHeight { get; set; } = 48;
    public int ButtonCornerRadius { get; set; } = 4;
    public double OutlinedButtonBorderWidth { get; set; } = 1;
    public double SliderHeight { get; set; } = 27;
    public double LineHeight { get; set; } = 1.4;
    public Thickness DialogMargin { get; set; } = new(40);
    public Thickness SnackbarMargin { get; set; } = new(8, 0, 8, 16);
}
