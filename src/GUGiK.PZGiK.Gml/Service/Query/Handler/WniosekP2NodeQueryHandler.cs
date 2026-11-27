using System.Xml;
namespace GUGiK.PZGiK.Gml;

public sealed class WniosekP2NodeQueryHandler
    : BaseQueryHandler, IQueryHandler<WniosekP2NodeQuery, WniosekP2>
{
    public async Task<WniosekP2> Handle(WniosekP2NodeQuery query)
    {
        XmlNode node = query.XmlNode;

        var result = new WniosekP2();

        XmlNode? obszarNode = null;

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

                if (name == "daneIdentyfikujaceObszar")
                {
                    obszarNode = c.FindFirstChildByLocalName("WniosekP2346DaneIdentyfikujaceObszar");
                    continue;
                }

                var text = c.InnerText?.Trim();

                if (string.IsNullOrEmpty(text))
                {
                    continue;
                }

                if (name == "zbiorDanych")
                {
                    result.ZbiorDanych = GmlEnumParser.ParseNullable<WniosekP2ZbiorDanychEGiB>(text);
                }
                else if (name == "wybranyObiekt")
                {
                    var e = GmlEnumParser.ParseNullable<WniosekP2WybranyObiektEGiB>(text);

                    if (e.HasValue)
                    {
                        result.WybraneObiekty.Add(e.Value);
                    }
                }
                else if (name == "zakresDzialkiEwidencyjne")
                {
                    result.ZakresDzialkiEwidencyjne = GmlEnumParser.ParseNullable<WniosekP2ZakresEGiB>(text);
                }
                else if (name == "zakresBudynki")
                {
                    result.ZakresBudynki = GmlEnumParser.ParseNullable<WniosekP2ZakresEGiB>(text);
                }
                else if (name == "wnioskodawcaInteres")
                {
                    result.WnioskodawcaInteres = GmlEnumParser.ParseNullable<WniosekP2WnioskodawcaInteres>(text);
                }
                else if (name == "interesPrawnyWynikajacyZ")
                {
                    result.InteresPrawnyWynikajacyZ = text;
                }
                else if (name == "interesPrawnyWZwiazkuZ")
                {
                    result.InteresPrawnyWZwiazkuZ = text;
                }
                else if (name == "dodatkoweWyjasnienia")
                {
                    result.DodatkoweWyjasnienia = text;
                }
            }
        }

        if (obszarNode != null)
        {
            result.DaneIdentyfikujaceObszar = await MessageBus.SendAsync(new WniosekP2346DaneIdentyfikujaceObszarNodeQuery(obszarNode));
        }

        return result;
    }
}
