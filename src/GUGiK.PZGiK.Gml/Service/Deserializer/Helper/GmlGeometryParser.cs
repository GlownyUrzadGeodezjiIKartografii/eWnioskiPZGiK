using System.Globalization;
using System.Xml;
using NetTopologySuite;
using NetTopologySuite.Geometries;
namespace GUGiK.PZGiK.Gml;

internal static class GmlGeometryParser
{
    private static List<Polygon> ReadPolygons(XmlNode multiSurfaceNode, bool strict = false)
    {
        var polygons = new List<Polygon>();

        var polygonNodes = strict
            ? ReadSurfaceMembers(multiSurfaceNode)
            : EnumerateDescendantsByLocalName(multiSurfaceNode, "Polygon");

        foreach (var polygonNode in polygonNodes)
        {
            var coords = TryReadExteriorRingCoordinates(polygonNode, strict);

            if (coords == null || coords.Count < 4)
            {
                if (strict) { throw new FormatException("Nieprawidłowy pierścień zewnętrzny poligonu GML."); }
                continue;
            }

            CloseRingIfNeeded(coords);

            var polygon = CreatePolygon(polygonNode, coords, strict);

            if (polygon == null)
            {
                if (strict) { throw new FormatException("Nieprawidłowy poligon GML."); }
                continue;
            }

            polygons.Add(polygon);
        }

        return polygons;
    }
    private static IEnumerable<XmlNode> ReadSurfaceMembers(XmlNode multiSurfaceNode)
    {
        foreach (var member in multiSurfaceNode.ChildNodes.OfType<XmlElement>()
                     .Where(element => element.LocalName is "surfaceMember" or "surfaceMembers"))
        {
            var surfaces = member.ChildNodes.OfType<XmlElement>().ToArray();

            if (surfaces.Length == 0 ||
                (member.LocalName == "surfaceMember" && surfaces.Length != 1) ||
                surfaces.Any(surface => surface.LocalName != "Polygon" || surface.NamespaceURI != multiSurfaceNode.NamespaceURI))
            {
                throw new FormatException("Nieprawidłowa powierzchnia w MultiSurface GML.");
            }

            foreach (var surface in surfaces)
            {
                yield return surface;
            }
        }
    }

    private static Polygon? CreatePolygon(XmlNode polygonNode, List<Coordinate> exterior, bool strict)
    {
        var srid = ResolveSrid(polygonNode, null);
        var factory = CreateFactory(srid);

        var shell = factory.CreateLinearRing(exterior.ToArray());

        if (!shell.IsValid) { return null; }

        var holes = new List<LinearRing>();

        foreach (var interiorNode in EnumerateChildrenByLocalName(polygonNode, "interior"))
        {
            var coords = TryReadRingCoordinates(interiorNode, strict);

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
    private static List<Coordinate>? TryReadExteriorRingCoordinates(XmlNode polygonNode, bool strict)
    {
        var exteriorNode = FindFirstChildOrDescendantByLocalName(polygonNode, "exterior");

        if (exteriorNode == null) { return null; }

        return TryReadRingCoordinates(exteriorNode, strict);
    }
    private static List<Coordinate>? TryReadRingCoordinates(XmlNode boundaryNode, bool strict)
    {
        var ringNode = FindFirstChildOrDescendantByLocalName(boundaryNode, "LinearRing");

        if (ringNode == null) { return null; }

        var dimension = ResolveSrsDimension(ringNode);

        var coordinates = ReadRingCoordinates(ringNode, dimension, strict);

        if (strict && coordinates is { Count: > 0 } && !coordinates[0].Equals2D(coordinates[^1]))
        {
            throw new FormatException("Niezamknięty pierścień poligonu GML.");
        }

        return coordinates;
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
    private static List<Coordinate>? ReadRingCoordinates(XmlNode linearRingNode, int dimension, bool strict)
    {
        var posListNode = FindFirstChildOrDescendantByLocalName(linearRingNode, "posList");

        if (posListNode != null)
        {
            var posList = posListNode.InnerText;

            if (string.IsNullOrWhiteSpace(posList)) { return null; }

            return ParsePosListFast(posList, dimension, strict);
        }

        List<Coordinate>? coords = null;

        foreach (var posNode in EnumerateChildrenByLocalName(linearRingNode, "pos"))
        {
            var text = posNode.InnerText;

            if (!strict && string.IsNullOrWhiteSpace(text)) { continue; }

            if (TryParsePosFast(text, dimension, out var x, out var y, strict))
            {
                coords ??= new List<Coordinate>(16);
                coords.Add(new Coordinate(x, y));
            }
            else if (strict)
            {
                throw new FormatException("Nieprawidłowe współrzędne poligonu GML.");
            }
        }

        return coords;
    }
    private static List<Coordinate> ParsePosListFast(string posList, int dimension, bool strict)
    {
        if (strict)
        {
            return ParseStrictPosList(posList, dimension);
        }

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
    private static List<Coordinate> ParseStrictPosList(string text, int dimension)
    {
        var coordinates = new List<Coordinate>();
        var ordinate = new double[dimension];
        var index = 0;

        while (true)
        {
            SkipWs(text, ref index, text.Length);
            if (index == text.Length) { return coordinates; }

            for (var axis = 0; axis < dimension; axis++)
            {
                SkipWs(text, ref index, text.Length);
                if (!TryReadDoubleToken(text, ref index, text.Length, out ordinate[axis]) || !double.IsFinite(ordinate[axis]))
                {
                    throw new FormatException("Nieprawidłowe współrzędne poligonu GML.");
                }
            }

            coordinates.Add(new Coordinate(ordinate[0], ordinate[1]));
        }
    }

    private static bool TryParsePosFast(string s, int dimension, out double x, out double y, bool strict)
    {
        x = default;
        y = default;

        if (strict)
        {
            var coordinates = ParseStrictPosList(s, dimension);
            if (coordinates.Count != 1) { return false; }

            x = coordinates[0].X;
            y = coordinates[0].Y;
            return true;
        }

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

    public static MultiPolygon? ParseOtherCoordinateSystem(XmlNode? geometryElement)
    {
        if (geometryElement == null) { return null; }

        var children = geometryElement.ChildNodes.OfType<XmlElement>().ToArray();
        if (children.Length != 1 || children[0].LocalName != "MultiSurface" ||
            children[0].NamespaceURI != "http://www.opengis.net/gml/3.2")
        {
            return CreateFactory(0).CreateMultiPolygon();
        }

        var multiSurface = children[0];

        var srid = ResolveSrid(multiSurface, null);
        try
        {
            var polygons = ReadPolygons(multiSurface, strict: true);
            return CreateFactory(ResolveSrid(multiSurface, polygons)).CreateMultiPolygon(polygons.ToArray());
        }
        catch (FormatException)
        {
            // An empty geometry retains the presence of the GML element for validation.
            return CreateFactory(srid).CreateMultiPolygon();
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
