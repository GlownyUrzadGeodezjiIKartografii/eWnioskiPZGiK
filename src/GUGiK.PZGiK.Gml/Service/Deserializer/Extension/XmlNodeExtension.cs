using System.Globalization;
using System.Xml;
namespace GUGiK.PZGiK.Gml;

internal static class XmlNodeExtension
{
    public static IEnumerable<XmlNode> EnumerateChildrenByLocalName(this XmlNode node, string localName)
    {
        var children = node.ChildNodes;

        if (children == null || children.Count == 0)
        {
            yield break;
        }

        for (int i = 0; i < children.Count; i++)
        {
            if (children[i] is XmlNode c && c.NodeType == XmlNodeType.Element && c.LocalName == localName)
            {
                yield return c;
            }
        }
    }
    public static XmlNode? FindFirstChildByLocalName(this XmlNode node, string localName)
    {
        var children = node.ChildNodes;

        if (children == null || children.Count == 0)
        {
            return null;
        }

        for (int i = 0; i < children.Count; i++)
        {
            if (children[i] is XmlNode c && c.NodeType == XmlNodeType.Element && c.LocalName == localName)
            {
                return c;
            }
        }

        return null;
    }
    public static bool TryGetTextByLocalName(this XmlNode node, string localName, out string? text)
    {
        text = null;
        if (node == null) return false;

        if (node.NodeType == XmlNodeType.Element &&
            string.Equals(node.LocalName, localName, StringComparison.Ordinal))
        {
            var t0 = node.InnerText;
            if (string.IsNullOrWhiteSpace(t0)) return false;

            text = t0.Trim();
            return true;
        }

        return false;
    }
    public static string? GetTextByLocalName(this XmlNode node, string localName)
    {
        if (node.TryGetTextByLocalName(localName, out var text))
        {
            return text;
        }

        return null;
    }
    public static List<string> GetTextCollectionByLocalName(this XmlNode node, string localName)
    {
        var result = new List<string>();

        var children = node.ChildNodes;

        if (children == null || children.Count == 0)
        {
            return result;
        }

        for (int i = 0; i < children.Count; i++)
        {
            if (children[i] is not XmlNode c || c.NodeType != XmlNodeType.Element || c.LocalName != localName)
            {
                continue;
            }

            var t = c.InnerText;

            if (t == null)
            {
                continue;
            }

            t = t.Trim();

            if (t.Length == 0)
            {
                continue;
            }

            result.Add(t);
        }

        return result;
    }
    public static int? GetIntegerByLocalName(this XmlNode node, string localName)
    {
        if (!node.TryGetTextByLocalName(localName, out var t))
        {
            return null;
        }

        if (int.TryParse(t, NumberStyles.Integer, CultureInfo.InvariantCulture, out var v))
        {
            return v;
        }

        return null;
    }
    public static DateOnly? GetDateOnlyByLocalName(this XmlNode node, string localName)
    {
        if (!node.TryGetTextByLocalName(localName, out var t))
        {
            return null;
        }

        if (DateOnly.TryParse(t, CultureInfo.InvariantCulture, DateTimeStyles.None, out var d))
        {
            return d;
        }

        return null;
    }
    public static string? GetAttributeValue(this XmlNode node, string attrName)
    {
        var v = node.Attributes?[attrName]?.Value;

        if (string.IsNullOrWhiteSpace(v))
        {
            return null;
        }

        return v.Trim();
    }
    public static bool TryGetFirstChildByLocalName(this XmlNode node, string localName, out XmlNode? child)
    {
        child = null;

        var children = node.ChildNodes;

        if (children == null || children.Count == 0)
        {
            return false;
        }

        for (int i = 0; i < children.Count; i++)
        {
            if (children[i] is XmlNode c && c.NodeType == XmlNodeType.Element && c.LocalName == localName)
            {
                child = c;
                return true;
            }
        }

        return false;
    }
}
