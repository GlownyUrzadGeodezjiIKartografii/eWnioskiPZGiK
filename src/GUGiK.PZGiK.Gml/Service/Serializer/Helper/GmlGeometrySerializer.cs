using System.Globalization;
using System.Xml;
using NetTopologySuite.Geometries;

namespace GUGiK.PZGiK.Gml;

internal static class GmlGeometrySerializer
{
    private const string _epsgUrnPrefix = "urn:ogc:def:crs:EPSG::";

    private static async Task WritePolygonAsync(XmlWriter w, string prefixGml, Polygon poly, string? srsName, int srsDimension)
    {
        await w.WriteStartElementAsync(prefixGml, "Polygon", null).ConfigureAwait(false);
        await WriteSrsAttributesAsync(w, srsName, srsDimension).ConfigureAwait(false);

        await w.WriteStartElementAsync(prefixGml, "exterior", null).ConfigureAwait(false);
        await WriteLinearRingAsync(w, prefixGml, poly.ExteriorRing, srsDimension).ConfigureAwait(false);
        await w.WriteEndElementAsync().ConfigureAwait(false);

        for (int i = 0; i < poly.NumInteriorRings; i++)
        {
            await w.WriteStartElementAsync(prefixGml, "interior", null).ConfigureAwait(false);
            await WriteLinearRingAsync(w, prefixGml, poly.GetInteriorRingN(i), srsDimension).ConfigureAwait(false);
            await w.WriteEndElementAsync().ConfigureAwait(false);
        }

        await w.WriteEndElementAsync().ConfigureAwait(false);
    }
    private static async Task WriteLinearRingAsync(XmlWriter w, string prefixGml, LineString ring, int srsDimension)
    {
        await w.WriteStartElementAsync(prefixGml, "LinearRing", null).ConfigureAwait(false);

        await w.WriteStartElementAsync(prefixGml, "posList", null).ConfigureAwait(false);
        await w.WriteAttributeStringAsync(null, "srsDimension", null, srsDimension.ToString(CultureInfo.InvariantCulture)).ConfigureAwait(false);

        await WritePosListAsync(w, ring).ConfigureAwait(false);

        await w.WriteEndElementAsync().ConfigureAwait(false);
        await w.WriteEndElementAsync().ConfigureAwait(false);
    }
    private static async Task WriteSrsAttributesAsync(XmlWriter w, string? srsName, int srsDimension)
    {
        if (!string.IsNullOrWhiteSpace(srsName))
        {
            await w.WriteAttributeStringAsync(null, "srsName", null, srsName).ConfigureAwait(false);
        }

        await w.WriteAttributeStringAsync(null, "srsDimension", null, srsDimension.ToString(CultureInfo.InvariantCulture)).ConfigureAwait(false);
    }
    private static async Task WritePosListAsync(XmlWriter w, LineString ring)
    {
        var seq = ring.CoordinateSequence;
        int n = seq.Count;

        for (int i = 0; i < n; i++)
        {
            if (i > 0)
            {
                await w.WriteStringAsync(" ").ConfigureAwait(false);
            }

            await w.WriteStringAsync(seq.GetX(i).ToString("R", CultureInfo.InvariantCulture)).ConfigureAwait(false);
            await w.WriteStringAsync(" ").ConfigureAwait(false);
            await w.WriteStringAsync(seq.GetY(i).ToString("R", CultureInfo.InvariantCulture)).ConfigureAwait(false);
        }
    }
    private static string? NormalizeSrsName(string? srsName)
    {
        if (string.IsNullOrWhiteSpace(srsName))
        {
            return null;
        }

        string s = srsName.Trim();

        if (s.StartsWith("urn:", StringComparison.OrdinalIgnoreCase))
        {
            return s;
        }

        if (s.StartsWith("EPSG:", StringComparison.OrdinalIgnoreCase))
        {
            return _epsgUrnPrefix + s.Substring(5);
        }

        if (int.TryParse(s, out _))
        {
            return _epsgUrnPrefix + s;
        }

        return s;
    }

    public static void WriteMultiSurface(XmlWriter w, string prefixGml, MultiPolygon? mp, string? srsName, int srsDimension = 2)
    {
        WriteMultiSurfaceAsync(w, prefixGml, mp, srsName, srsDimension).GetAwaiter().GetResult();
    }
    public static async Task WriteMultiSurfaceAsync(XmlWriter w, string prefixGml, MultiPolygon? mp, string? srsName, int srsDimension = 2)
    {
        if (mp == null || mp.NumGeometries == 0)
        {
            return;
        }

        string? normalized = NormalizeSrsName(srsName);

        await w.WriteStartElementAsync(prefixGml, "MultiSurface", null).ConfigureAwait(false);
        await WriteSrsAttributesAsync(w, normalized, srsDimension).ConfigureAwait(false);

        for (int i = 0; i < mp.NumGeometries; i++)
        {
            if (mp.GetGeometryN(i) is not Polygon poly)
            {
                continue;
            }

            await w.WriteStartElementAsync(prefixGml, "surfaceMember", null).ConfigureAwait(false);
            await WritePolygonAsync(w, prefixGml, poly, normalized, srsDimension).ConfigureAwait(false);
            await w.WriteEndElementAsync().ConfigureAwait(false);
        }

        await w.WriteEndElementAsync().ConfigureAwait(false);
    }
}
