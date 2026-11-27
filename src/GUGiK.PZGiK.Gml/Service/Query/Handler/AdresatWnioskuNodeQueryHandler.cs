using System.Xml;
namespace GUGiK.PZGiK.Gml;

public sealed class AdresatWnioskuNodeQueryHandler
    : BaseQueryHandler, IQueryHandler<AdresatWnioskuNodeQuery, AdresatWniosku>
{
    public async Task<AdresatWniosku> Handle(AdresatWnioskuNodeQuery query)
    {
        XmlNode node = query.XmlNode;

        var a = new AdresatWniosku();
        XmlNode? adresNode = null;

        var children = node.ChildNodes;

        if (children != null && children.Count > 0)
        {
            for (int i = 0; i < children.Count; i++)
            {
                if (children[i] is not XmlNode c || c.NodeType != XmlNodeType.Element)
                {
                    continue;
                }

                var name = c.LocalName;

                if (name == "adres")
                {
                    adresNode = c.FindFirstChildByLocalName("Adres");
                    continue;
                }

                var text = c.InnerText?.Trim();

                if (string.IsNullOrEmpty(text))
                {
                    continue;
                }

                if (name == "rodzajAdresata")
                {
                    a.RodzajAdresata = GmlEnumParser.ParseNullable<RodzajAdresata>(text);
                }
                else if (name == "teryt")
                {
                    a.Teryt = text;
                }
                else if (name == "nazwaOrganu")
                {
                    a.NazwaOrganu = text;
                }
                else if (name == "nazwaJednostkiOrganizacyjnej")
                {
                    a.NazwaJednostkiOrganizacyjnej = text;
                }
            }
        }

        if (adresNode != null)
        {
            a.Adres = await MessageBus.SendAsync(new AdresNodeQuery(adresNode));
        }

        return a;
    }
}
