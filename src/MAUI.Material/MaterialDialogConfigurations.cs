using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace MAUI.Material;

public abstract class BaseMaterialModalDialogConfiguration
{
    public virtual Color? BackgroundColor { get; set; }
    public virtual float CornerRadius { get; set; } = 4;
    public virtual Color? ScrimColor { get; set; } = Color.FromArgb("#51000000");
    public virtual Color? TintColor { get; set; }
    public virtual Thickness Margin { get; set; } = new(40);
}

public abstract class BaseMaterialDialogConfiguration : BaseMaterialModalDialogConfiguration
{
    public virtual string? MessageFontFamily { get; set; }
    public virtual Color? MessageTextColor { get; set; }
}

public abstract class BaseMaterialListDialogConfiguration : BaseMaterialModalDialogConfiguration
{
    public Color? TitleTextColor { get; set; }
    public string? TitleFontFamily { get; set; }
    public Color? TextColor { get; set; }
    public string? TextFontFamily { get; set; }
}

public class MaterialAlertDialogConfiguration : BaseMaterialDialogConfiguration
{
    public Color? TitleTextColor { get; set; }
    public string? TitleFontFamily { get; set; }
    public string? ButtonFontFamily { get; set; }
    public bool ButtonAllCaps { get; set; } = true;
}

public class MaterialConfirmationDialogConfiguration : BaseMaterialListDialogConfiguration
{
    public string? ButtonFontFamily { get; set; }
    public bool ButtonAllCaps { get; set; } = true;
    public Color? ControlSelectedColor { get; set; }
    public Color? ControlUnselectedColor { get; set; }
}

public class MaterialInputDialogConfiguration : MaterialAlertDialogConfiguration
{
    public int InputMaxLength { get; set; }
    public Color? InputPlaceholderColor { get; set; }
    public string? InputPlaceholderFontFamily { get; set; }
    public Color? InputTextColor { get; set; }
    public string? InputTextFontFamily { get; set; }
    public MaterialTextFieldInputType InputType { get; set; }
}

public class MaterialLoadingDialogConfiguration : BaseMaterialDialogConfiguration;
public class MaterialSimpleDialogConfiguration : BaseMaterialListDialogConfiguration;

public class MaterialSnackbarConfiguration : BaseMaterialDialogConfiguration
{
    public override Color? BackgroundColor { get; set; }
    public bool ButtonAllCaps { get; set; } = true;
    public string? ButtonFontFamily { get; set; }
    public override string? MessageFontFamily { get; set; }
    public override Color? MessageTextColor { get; set; }
    public override Color? TintColor { get; set; }
    public override Color? ScrimColor { get; set; } = Colors.Transparent;
    public override Thickness Margin { get; set; } = new(8, 0, 8, 16);
}
