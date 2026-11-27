using System.Xml;
namespace GUGiK.PZGiK.Gml;

public sealed class WniosekNodeQuery : BaseXmlNodeQuery, IQuery<Wniosek>
{
    public WniosekNodeQuery(XmlNode xmlNode) : base(xmlNode) { }
}
