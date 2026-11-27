using System.Text;
namespace GUGiK.PZGiK.Gml;

public sealed class WniosekSerializerSettings
{
    public string PrefixWnp { get; set; } = "wnp";
    public string PrefixGml { get; set; } = "gml";

    public Dictionary<string, string> Namespaces { get; } = new Dictionary<string, string>
    {
        ["wnp"] = WnpNamespace.Wnp,
        ["gml"] = WnpNamespace.Gml,
        ["xlink"] = "http://www.w3.org/1999/xlink",
        ["xsi"] = "http://www.w3.org/2001/XMLSchema-instance",
    };

    public bool Indent { get; set; } = true;
    public bool OmitXmlDeclaration { get; set; } = false;
    public bool CloseOutput { get; set; } = false;

    public Encoding Encoding { get; set; } = Encoding.UTF8;

    public string? SchemaLocation { get; set; }  = "https://geoportal.gov.pl/schemas/wniosek.epzgik.powiatowy/1.0 wniosek_epzgik_powiatowy_1.0.xsd";
}
