using System.Xml;
namespace GUGiK.PZGiK.Gml;

public sealed class WniosekPNodeQuery : BaseXmlNodeQuery, IQuery<WniosekP>
{
    public WniosekPNodeQuery(XmlNode xmlNode)
        : base(xmlNode)
    {
    }
}
