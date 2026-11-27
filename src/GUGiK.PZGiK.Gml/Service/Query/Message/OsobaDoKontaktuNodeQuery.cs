using System.Xml;
namespace GUGiK.PZGiK.Gml;

public sealed class OsobaDoKontaktuNodeQuery : BaseXmlNodeQuery, IQuery<OsobaDoKontaktu>
{
    public OsobaDoKontaktuNodeQuery(XmlNode xmlNode) : base(xmlNode) { }
}
