using System.ComponentModel;
using System.Globalization;

namespace MAUI.Material;

/// <summary>Resting and pressed elevation values for a Material control.</summary>
[TypeConverter(typeof(MaterialElevationTypeConverter))]
public readonly record struct MaterialElevation(double RestingElevation, double PressedElevation)
{
    public MaterialElevation(double uniformElevation) : this(uniformElevation, uniformElevation) { }

    public static implicit operator MaterialElevation(double uniformElevation) => new(uniformElevation);
}

public sealed class MaterialElevationTypeConverter : TypeConverter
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
            !double.TryParse(values[0], NumberStyles.Number, CultureInfo.InvariantCulture, out var resting) ||
            (values.Length == 2 && !double.TryParse(values[1], NumberStyles.Number, CultureInfo.InvariantCulture, out _)))
        {
            throw new FormatException($"'{text}' is not a valid Material elevation. Use 'resting' or 'resting, pressed'.");
        }

        if (values.Length == 1)
        {
            return new MaterialElevation(resting);
        }

        double.TryParse(values[1], NumberStyles.Number, CultureInfo.InvariantCulture, out var pressed);
        return new MaterialElevation(resting, pressed);
    }
}
