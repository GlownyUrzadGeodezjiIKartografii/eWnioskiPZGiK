using System.Reflection;
namespace GUGiK.PZGiK.Gml;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, AllowMultiple = false, Inherited = false)]
public sealed class GmlClassAttribute : Attribute
{
    public string GmlElementName { get; }

    public GmlClassAttribute(string gmlElementName)
    {
        if (string.IsNullOrWhiteSpace(gmlElementName))
        {
            throw new ArgumentNullException(nameof(gmlElementName));
        }

        GmlElementName = gmlElementName;
    }
}

public static class GmlClassExtension
{
    public static string GetGmlClassName(this Type type)
    {
        if (type is null)
        {
            throw new ArgumentNullException(nameof(type));
        }

        var attr = type.GetCustomAttribute<GmlClassAttribute>(inherit: false);

        return attr != null
            ? attr.GmlElementName
            : type.Name;
    }
}
