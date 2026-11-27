using System.Globalization;
using System.Xml;
using NetTopologySuite;
using NetTopologySuite.Geometries;
namespace GUGiK.PZGiK.Gml;

internal static class GmlGeometryParser
{
    private static List<Polygon> ReadPolygons(XmlNode multiSurfaceNode)
    {
        var polygons = new List<Polygon>();

        foreach (XmlNode polygonNode in EnumerateDescendantsByLocalName(multiSurfaceNode, "Polygon"))
        {
            var coords = TryReadExteriorRingCoordinates(polygonNode);

            if (coords == null) { continue; }
            if (coords.Count < 4) { continue; }

            CloseRingIfNeeded(coords);

            var polygon = CreatePolygon(polygonNode, coords);

            if (polygon == null) { continue; }

            polygons.Add(polygon);
        }

        return polygons;
    }
    private static Polygon? CreatePolygon(XmlNode polygonNode, List<Coordinate> exterior)
    {
        var srid = ResolveSrid(polygonNode, null);
        var factory = CreateFactory(srid);

        var shell = factory.CreateLinearRing(exterior.ToArray());

        if (!shell.IsValid) { return null; }

        var holes = new List<LinearRing>();

        foreach (var interiorNode in EnumerateChildrenByLocalName(polygonNode, "interior"))
        {
            var coords = TryReadRingCoordinates(interiorNode);

            if (coords == null || coords.Count < 4)
            {
                throw new FormatException("Nieprawidłowy pierścień wewnętrzny poligonu GML.");
            }

            CloseRingIfNeeded(coords);
            var hole = factory.CreateLinearRing(coords.ToArray());

            if (!hole.IsValid)
            {
                throw new FormatException("Nieprawidłowy pierścień wewnętrzny poligonu GML.");
            }

            holes.Add(hole);
        }

        return factory.CreatePolygon(shell, holes.ToArray());
    }
    private static int ResolveSrid(XmlNode scopeNode, List<Polygon>? polygons)
    {
        var srid = TryResolveSrid(scopeNode);

        if (srid.HasValue) { return srid.Value; }

        if (polygons != null && polygons.Count > 0)
        {
            foreach (var p in polygons)
            {
                if (p.SRID > 0) { return p.SRID; }
            }
        }

        return 0;
    }
    private static int? TryResolveSrid(XmlNode node)
    {
        var srid = TryGetSridFromNodeOrAncestors(node);

        if (srid.HasValue) { return srid; }

        srid = TryGetSridFromDescendants(node);

        if (srid.HasValue) { return srid; }

        return null;
    }
    private static int? TryGetSridFromNodeOrAncestors(XmlNode node)
    {
        XmlNode? cur = node;

        while (cur != null && cur.NodeType == XmlNodeType.Element)
        {
            var srsName = cur.Attributes?["srsName"]?.Value;
            var srid = TryParseEpsgFromSrsName(srsName);

            if (srid.HasValue) { return srid; }

            cur = cur.ParentNode;
        }

        return null;
    }
    private static int? TryGetSridFromDescendants(XmlNode node)
    {
        var stack = new Stack<XmlNode>();
        stack.Push(node);

        while (stack.Count > 0)
        {
            var cur = stack.Pop();

            var srsName = cur.Attributes?["srsName"]?.Value;
            var srid = TryParseEpsgFromSrsName(srsName);

            if (srid.HasValue) { return srid; }

            var children = cur.ChildNodes;

            if (children == null || children.Count == 0) { continue; }

            for (int i = children.Count - 1; i >= 0; i--)
            {
                if (children[i] is XmlNode c && c.NodeType == XmlNodeType.Element)
                {
                    stack.Push(c);
                }
            }
        }

        return null;
    }
    private static GeometryFactory CreateFactory(int srid)
    {
        var services = NtsGeometryServices.Instance;
        var precisionModel = services.DefaultPrecisionModel;
        var coordinateSequenceFactory = services.DefaultCoordinateSequenceFactory;

        return new GeometryFactory(precisionModel, srid, coordinateSequenceFactory);
    }
    private static List<Coordinate>? TryReadExteriorRingCoordinates(XmlNode polygonNode)
    {
        var exteriorNode = FindFirstChildOrDescendantByLocalName(polygonNode, "exterior");

        if (exteriorNode == null) { return null; }

        return TryReadRingCoordinates(exteriorNode);
    }
    private static List<Coordinate>? TryReadRingCoordinates(XmlNode boundaryNode)
    {
        var ringNode = FindFirstChildOrDescendantByLocalName(boundaryNode, "LinearRing");

        if (ringNode == null) { return null; }

        var dimension = ResolveSrsDimension(ringNode);

        return ReadRingCoordinates(ringNode, dimension);
    }
    private static int ResolveSrsDimension(XmlNode node)
    {
        XmlNode? cur = node;

        while (cur != null && cur.NodeType == XmlNodeType.Element)
        {
            var s = cur.Attributes?["srsDimension"]?.Value;

            if (!string.IsNullOrWhiteSpace(s) && int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out var dim))
            {
                if (dim >= 2 && dim <= 4) { return dim; }
            }

            cur = cur.ParentNode;
        }

        return 2;
    }
    private static void CloseRingIfNeeded(List<Coordinate> coords)
    {
        if (coords.Count == 0) { return; }

        var first = coords[0];
        var last = coords[^1];

        if (!first.Equals2D(last))
        {
            coords.Add(new Coordinate(first.X, first.Y));
        }
    }
    private static List<Coordinate>? ReadRingCoordinates(XmlNode linearRingNode, int dimension)
    {
        var posListNode = FindFirstChildOrDescendantByLocalName(linearRingNode, "posList");

        if (posListNode != null)
        {
            var posList = posListNode.InnerText;

            if (string.IsNullOrWhiteSpace(posList)) { return null; }

            return ParsePosListFast(posList, dimension);
        }

        List<Coordinate>? coords = null;

        foreach (var posNode in EnumerateChildrenByLocalName(linearRingNode, "pos"))
        {
            var text = posNode.InnerText;

            if (string.IsNullOrWhiteSpace(text)) { continue; }

            if (TryParsePosFast(text, dimension, out var x, out var y))
            {
                coords ??= new List<Coordinate>(16);
                coords.Add(new Coordinate(x, y));
            }
        }

        return coords;
    }
    private static List<Coordinate> ParsePosListFast(string posList, int dimension)
    {
        var coords = new List<Coordinate>(64);

        int len = posList.Length;
        int i = 0;

        while (i < len)
        {
            SkipWs(posList, ref i, len);

            if (i >= len) { break; }
            if (!TryReadDoubleToken(posList, ref i, len, out double x)) { break; }

            SkipWs(posList, ref i, len);

            if (i >= len) { break; }
            if (!TryReadDoubleToken(posList, ref i, len, out double y)) { break; }

            for (int k = 2; k < dimension; k++)
            {
                SkipWs(posList, ref i, len);

                if (i >= len) { break; }

                if (!TryReadDoubleToken(posList, ref i, len, out _)) { break; }
            }

            coords.Add(new Coordinate(x, y));
        }

        return coords;
    }
    private static bool TryParsePosFast(string s, int dimension, out double x, out double y)
    {
        x = default;
        y = default;

        int len = s.Length;
        int i = 0;

        SkipWs(s, ref i, len);

        if (i >= len) { return false; }
        if (!TryReadDoubleToken(s, ref i, len, out x)) { return false; }

        SkipWs(s, ref i, len);

        if (i >= len) { return false; }
        if (!TryReadDoubleToken(s, ref i, len, out y)) { return false; }

        for (int k = 2; k < dimension; k++)
        {
            SkipWs(s, ref i, len);

            if (i >= len) { break; }

            if (!TryReadDoubleToken(s, ref i, len, out _)) { break; }
        }

        return true;
    }
    private static void SkipWs(string s, ref int i, int len)
    {
        while (i < len && char.IsWhiteSpace(s[i]))
        {
            i++;
        }
    }
    private static bool TryReadDoubleToken(string s, ref int i, int len, out double value)
    {
        int start = i;

        while (i < len && !char.IsWhiteSpace(s[i]))
        {
            i++;
        }

        int tokenLen = i - start;

        if (tokenLen <= 0)
        {
            value = default;
            return false;
        }

        var span = s.AsSpan(start, tokenLen);

        return double.TryParse(span, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
    }
    private static int? TryParseEpsgFromSrsName(string? srsName)
    {
        if (string.IsNullOrWhiteSpace(srsName)) { return null; }

        srsName = srsName.Trim();

        int idxColon = srsName.LastIndexOf(':');
        int idxSlash = srsName.LastIndexOf('/');

        int idx = Math.Max(idxColon, idxSlash);

        if (idx < 0 || idx + 1 >= srsName.Length)
        {
            if (int.TryParse(srsName, NumberStyles.Integer, CultureInfo.InvariantCulture, out var v0)) { return v0; }
            return null;
        }

        var tail = srsName.Substring(idx + 1);

        int end = 0;

        while (end < tail.Length && char.IsDigit(tail[end]))
        {
            end++;
        }

        if (end <= 0) { return null; }

        var digits = tail.Substring(0, end);

        if (int.TryParse(digits, NumberStyles.Integer, CultureInfo.InvariantCulture, out var v)) { return v; }

        return null;
    }
    private static XmlNode? FindFirstChildOrDescendantByLocalName(XmlNode root, string localName)
    {
        var direct = FindFirstChildByLocalName(root, localName);

        if (direct != null) { return direct; }

        return FindFirstDescendantByLocalName(root, localName);
    }
    private static XmlNode? FindFirstChildByLocalName(XmlNode node, string localName)
    {
        var children = node.ChildNodes;

        if (children == null || children.Count == 0) { return null; }

        foreach (XmlNode c in children)
        {
            if (c.NodeType != XmlNodeType.Element) { continue; }
            if (c.LocalName == localName) { return c; }
        }

        return null;
    }
    private static IEnumerable<XmlNode> EnumerateChildrenByLocalName(XmlNode node, string localName)
    {
        var children = node.ChildNodes;

        if (children == null || children.Count == 0) { yield break; }

        foreach (XmlNode c in children)
        {
            if (c.NodeType != XmlNodeType.Element) { continue; }
            if (c.LocalName != localName) { continue; }

            yield return c;
        }
    }
    private static XmlNode? FindFirstDescendantByLocalName(XmlNode root, string localName)
    {
        foreach (var n in EnumerateDescendantsByLocalName(root, localName))
        {
            return n;
        }

        return null;
    }
    private static IEnumerable<XmlNode> EnumerateDescendantsByLocalName(XmlNode root, string localName)
    {
        var stack = new Stack<XmlNode>();
        stack.Push(root);

        while (stack.Count > 0)
        {
            var node = stack.Pop();

            if (node.NodeType == XmlNodeType.Element && node.LocalName == localName)
            {
                yield return node;
            }

            var children = node.ChildNodes;

            if (children == null || children.Count == 0) { continue; }

            for (int i = children.Count - 1; i >= 0; i--)
            {
                if (children[i] is XmlNode c && c.NodeType == XmlNodeType.Element)
                {
                    stack.Push(c);
                }
            }
        }
    }

    public static MultiPolygon? ParseMultiSurfaceToMultiPolygon(XmlNode? multiSurfaceNode)
    {
        if (multiSurfaceNode == null) { return null; }

        var polygons = ReadPolygons(multiSurfaceNode);

        if (polygons.Count == 0) { return null; }

        var srid = ResolveSrid(multiSurfaceNode, polygons);
        var factory = CreateFactory(srid);

        return factory.CreateMultiPolygon(polygons.ToArray());
    }
}
