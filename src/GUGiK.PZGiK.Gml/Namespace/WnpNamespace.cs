using System.Xml;
namespace GUGiK.PZGiK.Gml;

public static class WnpNamespace
{
    public const string Wnp = "https://geoportal.gov.pl/schemas/wniosek.epzgik.powiatowy/1.0";
    public const string Gml = "http://www.opengis.net/gml/3.2";

    public static XmlNamespaceManager Create(XmlNameTable nameTable)
    {
        var ns = new XmlNamespaceManager(nameTable);
        ns.AddNamespace("wnp", Wnp);
        ns.AddNamespace("gml", Gml);
        ns.AddNamespace("xlink", "http://www.w3.org/1999/xlink");
        ns.AddNamespace("xsi", "http://www.w3.org/2001/XMLSchema-instance");
        return ns;
    }
}
