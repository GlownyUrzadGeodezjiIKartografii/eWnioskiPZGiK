using System.Collections.Concurrent;
using System.Reflection;
namespace GUGiK.PZGiK.Gml;

internal static class GmlEnumParser
{
    private static readonly ConcurrentDictionary<Type, object> _mapCache = new();
    private static Dictionary<string, TEnum> GetOrBuildMap<TEnum>()
        where TEnum : struct, Enum
    {
        var t = typeof(TEnum);

        return (Dictionary<string, TEnum>)_mapCache.GetOrAdd(t, _ => BuildMap<TEnum>());
    }
    private static Dictionary<string, TEnum> BuildMap<TEnum>()
        where TEnum : struct, Enum
    {
        var t = typeof(TEnum);

        var dict = new Dictionary<string, TEnum>(StringComparer.OrdinalIgnoreCase);

        foreach (var f in t.GetFields(BindingFlags.Public | BindingFlags.Static))
        {
            var enumValue = (TEnum)f.GetValue(null)!;

            foreach (var cad in CustomAttributeData.GetCustomAttributes(f))
            {
                var attrType = cad.AttributeType;

                if (attrType.Name is not ("GmlEnumAttribute" or "GmlEnum"))
                    continue;

                string? val = cad.ConstructorArguments
                    .FirstOrDefault(a => a.ArgumentType == typeof(string)).Value as string;

                if (val == null)
                {
                    val = cad.NamedArguments
                        .Where(na => na.TypedValue.ArgumentType == typeof(string))
                        .Select(na => na.TypedValue.Value as string)
                        .FirstOrDefault(s => !string.IsNullOrWhiteSpace(s));
                }

                if (string.IsNullOrWhiteSpace(val))
                    continue;

                dict[val] = enumValue;
            }
        }

        return dict;
    }

    public static TEnum? ParseNullable<TEnum>(string? value)
       where TEnum : struct, Enum
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        if (Enum.TryParse<TEnum>(value, ignoreCase: true, out var byName) &&
            Enum.IsDefined(typeof(TEnum), byName))
        {
            return byName;
        }

        var map = GetOrBuildMap<TEnum>();
        return map.TryGetValue(value, out var parsed) ? parsed : (TEnum?)null;
    }
}
