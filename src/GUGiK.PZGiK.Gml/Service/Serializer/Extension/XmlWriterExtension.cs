using System.Globalization;
using System.Xml;
namespace GUGiK.PZGiK.Gml;

internal static class XmlWriterExtension
{
    public static void WriteElementStringIfNotNull(this XmlWriter w, string prefix, string localName, string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return;
        }

        w.WriteStartElement(prefix, localName, null);
        w.WriteString(value);
        w.WriteEndElement();
    }
    public static void WriteElementDateOnlyIfNotNull(this XmlWriter w, string prefix, string localName, DateOnly? value)
    {
        if (!value.HasValue)
        {
            return;
        }

        w.WriteStartElement(prefix, localName, null);
        w.WriteString(value.Value.ToString("yyyy-MM-dd"));
        w.WriteEndElement();
    }
    public static void WriteElementIntIfNotNull(this XmlWriter w, string prefix, string localName, int? value)
    {
        if (!value.HasValue)
        {
            return;
        }

        w.WriteStartElement(prefix, localName, null);
        w.WriteValue(value.Value);
        w.WriteEndElement();
    }
    public static async Task WriteElementStringIfNotNullAsync(this XmlWriter w, string prefix, string localName, string ns, string? value)
    {
        if (w is null) throw new ArgumentNullException(nameof(w));
        if (string.IsNullOrEmpty(value)) return;

        await w.WriteStartElementAsync(prefix, localName, ns).ConfigureAwait(false);
        await w.WriteStringAsync(value).ConfigureAwait(false);
        await w.WriteEndElementAsync().ConfigureAwait(false);
    }
    public static Task WriteElementStringIfNotNullAsync<TEnum>(this XmlWriter w, string prefix, string localName, string ns, TEnum? value)
        where TEnum : struct, Enum
    {
        return w.WriteElementStringIfNotNullAsync(prefix, localName, ns, value.ToGmlValueOrNull());
    }
    public static async Task WriteElementIntIfNotNullAsync(this XmlWriter w, string prefix, string localName, string ns, int? value)
    {
        if (!value.HasValue) return;

        await w.WriteStartElementAsync(prefix, localName, ns).ConfigureAwait(false);
        await w.WriteStringAsync(value.Value.ToString(CultureInfo.InvariantCulture)).ConfigureAwait(false);
        await w.WriteEndElementAsync().ConfigureAwait(false);
    }
}
