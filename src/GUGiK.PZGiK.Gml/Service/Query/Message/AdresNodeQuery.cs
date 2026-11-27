using System.Xml;
namespace GUGiK.PZGiK.Gml;

public sealed class AdresNodeQuery : BaseXmlNodeQuery, IQuery<Adres>
{
    public AdresNodeQuery(XmlNode xmlNode) : base(xmlNode) { }
}
