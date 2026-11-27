using System.Xml;
namespace GUGiK.PZGiK.Gml;

public abstract class BaseXmlNodeQuery
{
    protected BaseXmlNodeQuery(XmlNode xmlNode)
    {
        XmlNode = xmlNode;
    }

    public XmlNode XmlNode { get; }
}
