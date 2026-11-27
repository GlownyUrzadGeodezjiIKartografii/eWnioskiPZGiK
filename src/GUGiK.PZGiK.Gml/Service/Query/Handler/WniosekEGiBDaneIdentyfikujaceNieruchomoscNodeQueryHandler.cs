using System.Xml;
namespace GUGiK.PZGiK.Gml;

public sealed class WniosekEGiBDaneIdentyfikujaceNieruchomoscNodeQueryHandler
    : BaseQueryHandler, IQueryHandler<WniosekEGiBDaneIdentyfikujaceNieruchomoscNodeQuery, WniosekEGiBDaneIdentyfikujaceNieruchomosc>
{
    public async Task<WniosekEGiBDaneIdentyfikujaceNieruchomosc> Handle(WniosekEGiBDaneIdentyfikujaceNieruchomoscNodeQuery query)
    {
        XmlNode node = query.XmlNode;

        var d = new WniosekEGiBDaneIdentyfikujaceNieruchomosc();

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
                    var adresNode = c.FindFirstChildByLocalName("Adres");

                    if (adresNode != null)
                    {
                        d.Adres = await MessageBus.SendAsync(new AdresNodeQuery(adresNode));
                    }

                    continue;
                }

                var text = c.InnerText?.Trim();

                if (string.IsNullOrEmpty(text))
                {
                    continue;
                }

                if (name == "powiat")
                {
                    d.Powiat = text;
                }
                else if (name == "gmina")
                {
                    d.Gmina = text;
                }
                else if (name == "obreb")
                {
                    d.Obreb = text;
                }
                else if (name == "nrJednostkiRejestrowej")
                {
                    d.NrJednostkiRejestrowej = text;
                }
                else if (name == "numerDzialkiEwidencyjnej")
                {
                    d.NumeryDzialekEwidencyjnych.Add(text);
                }
                else if (name == "numerBudynku")
                {
                    d.NumeryBudynkow.Add(text);
                }
                else if (name == "numerLokalu")
                {
                    d.NumeryLokali.Add(text);
                }
                else if (name == "numerKw")
                {
                    d.NumeryKw.Add(text);
                }
            }
        }

        return d;
    }
}
