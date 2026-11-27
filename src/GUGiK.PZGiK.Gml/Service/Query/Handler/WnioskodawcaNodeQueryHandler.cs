using System.Xml;
namespace GUGiK.PZGiK.Gml;

public sealed class WnioskodawcaNodeQueryHandler
    : BaseQueryHandler, IQueryHandler<WnioskodawcaNodeQuery, Wnioskodawca>
{
    public async Task<Wnioskodawca> Handle(WnioskodawcaNodeQuery query)
    {
        XmlNode node = query.XmlNode;

        var w = new Wnioskodawca();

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

                if (name == "imie")
                {
                    w.Imie = text;
                }
                else if (name == "nazwisko")
                {
                    w.Nazwisko = text;
                }
                else if (name == "nazwa")
                {
                    w.Nazwa = text;
                }
                else if (name == "email")
                {
                    w.Email = text;
                }
                else if (name == "nrTelefonu")
                {
                    w.NrTelefonu = text;
                }
                else if (name == "pesel")
                {
                    w.Pesel = text;
                }
                else if (name == "regon")
                {
                    w.Regon = text;
                }
                else if (name == "rodzajWnioskodawcy")
                {
                    w.RodzajWnioskodawcy = GmlEnumParser.ParseNullable<RodzajWnioskodawcy>(text);
                }
            }
        }

        if (adresNode != null)
        {
            w.Adres = await MessageBus.SendAsync(new AdresNodeQuery(adresNode));
        }

        return w;
    }
}
