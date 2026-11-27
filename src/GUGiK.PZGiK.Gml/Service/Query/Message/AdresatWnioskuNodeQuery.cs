using System.Xml;
namespace GUGiK.PZGiK.Gml;

public sealed class AdresatWnioskuNodeQuery : BaseXmlNodeQuery, IQuery<AdresatWniosku>
{
    public AdresatWnioskuNodeQuery(XmlNode xmlNode) : base(xmlNode) { }
}
