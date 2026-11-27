using System.Collections.Concurrent;
using System.Globalization;
using System.Linq.Expressions;
using System.Reflection;
using System.Xml;
using NetTopologySuite.Geometries;
namespace GUGiK.PZGiK.Gml;

internal static class GmlPropertyWriter
{
    private static readonly ConcurrentDictionary<MemberInfo, string> _nameCache = new();
    private static readonly ConcurrentDictionary<string, Delegate> _getterCache = new();

    private static PropertyInfo GetPropertyInfo(LambdaExpression expr)
    {
        Expression body = expr.Body;

        if (body is UnaryExpression u && u.NodeType == ExpressionType.Convert)
        {
            body = u.Operand;
        }

        if (body is not MemberExpression m || m.Member is not PropertyInfo p)
        {
            throw new ArgumentException("Wyrażenie musi wskazywać właściwość, np. x => x.Imie", nameof(expr));
        }

        return p;
    }
    private static string GetGmlNameCached(PropertyInfo prop)
    {
        return _nameCache.GetOrAdd(prop, _ => prop.GetGmlName());
    }
    private static Func<T, TValue> GetGetter<T, TValue>(Expression<Func<T, TValue>> expr)
    {
        var key = $"{typeof(T).FullName}|{typeof(TValue).FullName}|{expr}";
        var del = _getterCache.GetOrAdd(key, _ => expr.Compile());
        return (Func<T, TValue>)del;
    }

    public static string GetName<T, TValue>(Expression<Func<T, TValue>> expr)
    {
        if (expr is null)
        {
            throw new ArgumentNullException(nameof(expr));
        }

        var prop = GetPropertyInfo(expr);
        return GetGmlNameCached(prop);
    }
    public static Task StartClassAsync<T>(XmlWriter w, string prefix, string ns)
    {
        var name = typeof(T).GetGmlClassName();
        return w.WriteStartElementAsync(prefix, name, ns);
    }
    public static Task StartObjectPropAsync<T, TValue>(XmlWriter w, string prefix, string ns, Expression<Func<T, TValue?>> expr)
    {
        if (expr is null)
        {
            throw new ArgumentNullException(nameof(expr));
        }

        var prop = GetPropertyInfo(expr);
        var name = GetGmlNameCached(prop);
        return w.WriteStartElementAsync(prefix, name, ns);
    }
    public static async Task WriteElementDateOnlyIfNotNullAsync(this XmlWriter w, string prefix, string localName, string ns, DateOnly? value)
    {
        if (!value.HasValue)
        {
            return;
        }

        await w.WriteStartElementAsync(prefix, localName, ns).ConfigureAwait(false);
        await w.WriteStringAsync(value.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)).ConfigureAwait(false);
        await w.WriteEndElementAsync().ConfigureAwait(false);
    }
    public static async Task WriteDateOnlyPropIfNotNullAsync<T>(XmlWriter w, string prefix, string ns, T obj, Expression<Func<T, DateOnly?>> propertyExpr)
    {
        if (w is null)
        {
            throw new ArgumentNullException(nameof(w));
        }

        if (obj is null)
        {
            throw new ArgumentNullException(nameof(obj));
        }

        if (propertyExpr is null)
        {
            throw new ArgumentNullException(nameof(propertyExpr));
        }

        var prop = GetPropertyInfo(propertyExpr);
        var name = GetGmlNameCached(prop);
        var getter = GetGetter(propertyExpr);
        var value = getter(obj);

        await w.WriteElementDateOnlyIfNotNullAsync(prefix, name, ns, value).ConfigureAwait(false);
    }
    public static async Task WriteEnumPropIfNotNullAsync<T, TEnum>(XmlWriter w, string prefix, string ns, T obj, Expression<Func<T, TEnum?>> propertyExpr)
        where TEnum : struct, Enum
    {
        if (w is null)
        {
            throw new ArgumentNullException(nameof(w));
        }

        if (obj is null)
        {
            throw new ArgumentNullException(nameof(obj));
        }

        if (propertyExpr is null)
        {
            throw new ArgumentNullException(nameof(propertyExpr));
        }

        var prop = GetPropertyInfo(propertyExpr);
        var name = GetGmlNameCached(prop);
        var getter = GetGetter(propertyExpr);
        var value = getter(obj);

        await w.WriteElementStringIfNotNullAsync(prefix, name, ns, value.ToGmlValueOrNull()).ConfigureAwait(false);
    }
    public static async Task WriteEnumListPropAsync<T, TEnum, TList>(XmlWriter w, string prefix, string ns, T obj, Expression<Func<T, TList>> propertyExpr)
        where TEnum : struct, Enum
        where TList : IList<TEnum>
    {
        if (w is null)
        {
            throw new ArgumentNullException(nameof(w));
        }

        if (obj is null)
        {
            throw new ArgumentNullException(nameof(obj));
        }

        if (propertyExpr is null)
        {
            throw new ArgumentNullException(nameof(propertyExpr));
        }

        var prop = GetPropertyInfo(propertyExpr);
        var name = GetGmlNameCached(prop);
        var getter = GetGetter(propertyExpr);
        var list = getter(obj);

        if (list is null)
        {
            return;
        }

        for (int i = 0; i < list.Count; i++)
        {
            await w.WriteElementStringIfNotNullAsync(prefix, name, ns, list[i].ToGmlValue()).ConfigureAwait(false);
        }
    }
    public static Task WriteEnumListPropAsync<T, TEnum>(XmlWriter w, string prefix, string ns, T obj, Expression<Func<T, IList<TEnum>>> propertyExpr)
        where TEnum : struct, Enum
    {
        return WriteEnumListPropAsync<T, TEnum, IList<TEnum>>(w, prefix, ns, obj, propertyExpr);
    }
    public static async Task WriteIntPropIfNotNullAsync<T>(XmlWriter w, string prefix, string ns, T obj, Expression<Func<T, int?>> propertyExpr)
    {
        if (w is null)
        {
            throw new ArgumentNullException(nameof(w));
        }

        if (obj is null)
        {
            throw new ArgumentNullException(nameof(obj));
        }

        if (propertyExpr is null)
        {
            throw new ArgumentNullException(nameof(propertyExpr));
        }

        var prop = GetPropertyInfo(propertyExpr);
        var name = GetGmlNameCached(prop);
        var getter = GetGetter(propertyExpr);
        var value = getter(obj);

        await w.WriteElementIntIfNotNullAsync(prefix, name, ns, value).ConfigureAwait(false);
    }
    public static async Task WriteStringPropIfNotNullAsync<T>(XmlWriter w, string prefix, string ns, T obj, Expression<Func<T, string?>> propertyExpr)
    {
        if (w is null)
        {
            throw new ArgumentNullException(nameof(w));
        }

        if (obj is null)
        {
            throw new ArgumentNullException(nameof(obj));
        }

        if (propertyExpr is null)
        {
            throw new ArgumentNullException(nameof(propertyExpr));
        }

        var prop = GetPropertyInfo(propertyExpr);
        var name = GetGmlNameCached(prop);
        var getter = GetGetter(propertyExpr);
        var value = getter(obj);

        await w.WriteElementStringIfNotNullAsync(prefix, name, ns, value).ConfigureAwait(false);
    }
    public static async Task WriteBoolPropIfNotNullAsync<T>(XmlWriter w, string prefix, string ns, T obj, Expression<Func<T, bool?>> propertyExpr)
    {
        if (w is null)
        {
            throw new ArgumentNullException(nameof(w));
        }

        if (obj is null)
        {
            throw new ArgumentNullException(nameof(obj));
        }

        if (propertyExpr is null)
        {
            throw new ArgumentNullException(nameof(propertyExpr));
        }

        var prop = GetPropertyInfo(propertyExpr);
        var name = GetGmlNameCached(prop);
        var getter = GetGetter(propertyExpr);
        var value = getter(obj);

        if (value.HasValue == false)
        {
            return;
        }

        await w.WriteElementStringAsync(
            prefix,
            name,
            ns,
            value.Value ? "true" : "false").ConfigureAwait(false);
    }
    public static async Task WriteStringListPropAsync<T, TList>(XmlWriter w, string prefix, string ns, T obj, Expression<Func<T, TList>> propertyExpr)
        where TList : IList<string>
    {
        if (w is null)
        {
            throw new ArgumentNullException(nameof(w));
        }

        if (obj is null)
        {
            throw new ArgumentNullException(nameof(obj));
        }

        if (propertyExpr is null)
        {
            throw new ArgumentNullException(nameof(propertyExpr));
        }

        var prop = GetPropertyInfo(propertyExpr);
        var name = GetGmlNameCached(prop);
        var getter = GetGetter(propertyExpr);
        var list = getter(obj);

        if (list is null)
        {
            return;
        }

        for (int i = 0; i < list.Count; i++)
        {
            await w.WriteElementStringIfNotNullAsync(prefix, name, ns, list[i]).ConfigureAwait(false);
        }
    }
    public static async Task WriteMultiPolygonPropIfNotNullAsync<T>(XmlWriter w, WniosekSerializerSettings s, T obj, Expression<Func<T, MultiPolygon?>> propertyExpr)
    {
        if (w is null)
        {
            throw new ArgumentNullException(nameof(w));
        }

        if (s is null)
        {
            throw new ArgumentNullException(nameof(s));
        }

        if (obj is null)
        {
            throw new ArgumentNullException(nameof(obj));
        }

        if (propertyExpr is null)
        {
            throw new ArgumentNullException(nameof(propertyExpr));
        }

        var prop = GetPropertyInfo(propertyExpr);
        var wrapperName = GetGmlNameCached(prop);
        var getter = GetGetter(propertyExpr);
        var mp = getter(obj);

        if (mp is null)
        {
            return;
        }

        var srid = mp.SRID.ToString();

        await w.WriteStartElementAsync(s.PrefixWnp, wrapperName, WnpNamespace.Wnp).ConfigureAwait(false);
        await GmlGeometrySerializer.WriteMultiSurfaceAsync(w, s.PrefixGml, mp, srid).ConfigureAwait(false);
        await w.WriteEndElementAsync().ConfigureAwait(false);
    }
}
