using System.Xml;
namespace GUGiK.PZGiK.Gml;

public sealed class WnioskodawcaNodeQuery : BaseXmlNodeQuery, IQuery<Wnioskodawca>
{
    public WnioskodawcaNodeQuery(XmlNode xmlNode) : base(xmlNode) { }
}
