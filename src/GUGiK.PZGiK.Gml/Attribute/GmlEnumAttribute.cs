using System.Reflection;
namespace GUGiK.PZGiK.Gml;

[AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = false)]
public sealed class GmlEnumAttribute : Attribute
{
    public string Value { get; }
    public GmlEnumAttribute(string value) => Value = value ?? throw new ArgumentNullException(nameof(value));
}

public static class GmlEnumExtensions
{
    public static string ToGmlValue(this Enum value)
    {
        if (value is null) return string.Empty;

        var type = value.GetType();
        var name = Enum.GetName(type, value);
        if (name is null) return value.ToString();

        var field = type.GetField(name, BindingFlags.Public | BindingFlags.Static);
        var attr = field?.GetCustomAttribute<GmlEnumAttribute>(inherit: false);

        return attr?.Value ?? name;
    }
    public static string? ToGmlValueOrNull<TEnum>(this TEnum? value)
        where TEnum : struct, Enum
    {
        return value.HasValue ? value.Value.ToGmlValue() : null;
    }
}
