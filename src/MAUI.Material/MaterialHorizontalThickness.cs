using System.ComponentModel;
using System.Globalization;

namespace MAUI.Material;

[TypeConverter(typeof(MaterialHorizontalThicknessTypeConverter))]
public readonly record struct MaterialHorizontalThickness(double Left, double Right)
{
    public MaterialHorizontalThickness(double uniformSize) : this(uniformSize, uniformSize) { }
    public bool IsUniformSize => Left == Right;
    public static implicit operator MaterialHorizontalThickness(double uniformSize) => new(uniformSize);
}

public sealed class MaterialHorizontalThicknessTypeConverter : TypeConverter
{
    public override bool CanConvertFrom(ITypeDescriptorContext? context, Type sourceType) =>
        sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);

    public override object? ConvertFrom(ITypeDescriptorContext? context, CultureInfo? culture, object value)
    {
        if (value is not string text)
        {
            return base.ConvertFrom(context, culture, value);
        }

        var values = text.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        if (values.Length is < 1 or > 2 ||
            !double.TryParse(values[0], NumberStyles.Number, CultureInfo.InvariantCulture, out var left) ||
            (values.Length == 2 && !double.TryParse(values[1], NumberStyles.Number, CultureInfo.InvariantCulture, out _)))
        {
            throw new FormatException($"'{text}' is not a valid horizontal thickness.");
        }

        if (values.Length == 1)
        {
            return new MaterialHorizontalThickness(left);
        }

        double.TryParse(values[1], NumberStyles.Number, CultureInfo.InvariantCulture, out var right);
        return new MaterialHorizontalThickness(left, right);
    }
}
