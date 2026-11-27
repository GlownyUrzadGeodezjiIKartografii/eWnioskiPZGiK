using System.Collections.Concurrent;
using System.Reflection;
namespace GUGiK.PZGiK.Gml;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
public sealed class GmlAttributeAttribute : Attribute
{
    public string Value { get; }
    public GmlAttributeAttribute(string value) => Value = value ?? throw new ArgumentNullException(nameof(value));
}

public static class GmlPropertyExtensions
{
    private static readonly ConcurrentDictionary<PropertyInfo, string> _nameCache = new();

    public static string GetGmlName(this PropertyInfo property)
    {
        if (property is null)
        {
            throw new ArgumentNullException(nameof(property));
        }

        return _nameCache.GetOrAdd(property, p =>
        {
            var attr = p.GetCustomAttribute<GmlAttributeAttribute>(inherit: true);
            return attr?.Value ?? p.Name;
        });
    }
}
