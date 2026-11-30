using System.Xml;
using NetTopologySuite.Geometries;
namespace GUGiK.PZGiK.Gml;

internal static class DaneIdentyfikujaceObszarMapper
{
    private static XmlNode? SelectMultiSurface(XmlNode node, string wrapperLocalName)
    {
        return node.SelectSingleNode($"*[local-name()='{wrapperLocalName}']/*[local-name()='MultiSurface']");
    }
    private static MultiPolygon? Parse(XmlNode? multiSurface) => GmlGeometryParser.ParseMultiSurfaceToMultiPolygon(multiSurface);

    public static void MapBase(XmlNode node, DaneIdentyfikujaceObszar target)
    {
        foreach (var s in node.GetTextCollectionByLocalName("jednostkaPodzialuTerytKraju"))
        {
            target.JednostkiPodzialuTerytKraju.Add(s);
        }

        foreach (var s in node.GetTextCollectionByLocalName("jednostkaPodzialuDlaCelowEGiB"))
        {
            target.JednostkiPodzialuDlaCelowEGiB.Add(s);
        }

        target.LiczbaZalacznikowGraficznych = node.GetIntegerByLocalName("liczbaZalacznikowGraficznych");

        target.WspolrzedneWielokataWUkl2000 = Parse(SelectMultiSurface(node, "wspolrzedneWielokataWUkl2000"));

        target.WspolrzedneWielokataWUklInnym = GmlGeometryParser.ParseOtherCoordinateSystem(node.FindFirstChildByLocalName("wspolrzedneWielokataWUklInnym"));
        target.WspolrzedneWielokataWUklInnymLiczbaZalacznikow = node.FindFirstChildByLocalName("wspolrzedneWielokataWUklInnymLiczbaZalacznikow")?.GetIntegerByLocalName("wspolrzedneWielokataWUklInnymLiczbaZalacznikow");
        target.WspolrzedneWielokataWUklInnymOpis = node.FindFirstChildByLocalName("wspolrzedneWielokataWUklInnymOpis")?.InnerText;

        target.ObszarOkreslonyWektorowoWUkl2000 = Parse(SelectMultiSurface(node, "obszarOkreslonyWektorowoWUkl2000"));

        target.ObszarOkreslonyWektorowoWUklInnym = GmlGeometryParser.ParseOtherCoordinateSystem(node.FindFirstChildByLocalName("obszarOkreslonyWektorowoWUklInnym"));
        target.ObszarOkreslonyWektorowoWUklInnymLiczbaZalacznikow = node.FindFirstChildByLocalName("obszarOkreslonyWektorowoWUklInnymLiczbaZalacznikow")?.GetIntegerByLocalName("obszarOkreslonyWektorowoWUklInnymLiczbaZalacznikow");
        target.ObszarOkreslonyWektorowoWUklInnymOpis = node.FindFirstChildByLocalName("obszarOkreslonyWektorowoWUklInnymOpis")?.InnerText;
    }
    public static void MapBase(XmlNode node, WniosekP5DaneIdentyfikujaceObszar target)
    {
        foreach (var s in node.GetTextCollectionByLocalName("jednostkaPodzialuTerytKraju"))
        {
            target.JednostkiPodzialuTerytKraju.Add(s);
        }

        foreach (var s in node.GetTextCollectionByLocalName("jednostkaPodzialuDlaCelowEGiB"))
        {
            target.JednostkiPodzialuDlaCelowEGiB.Add(s);
        }

        target.DodatkoweWyjasnienia = node.GetTextByLocalName("dodatkoweWyjasnienia");
    }
}
