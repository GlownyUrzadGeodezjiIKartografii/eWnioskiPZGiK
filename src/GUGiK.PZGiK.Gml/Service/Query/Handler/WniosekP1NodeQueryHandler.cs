using System.Xml;
namespace GUGiK.PZGiK.Gml;

public sealed class WniosekP1NodeQueryHandler
    : BaseQueryHandler, IQueryHandler<WniosekP1NodeQuery, WniosekP1>
{
    public async Task<WniosekP1> Handle(WniosekP1NodeQuery query)
    {
        XmlNode node = query.XmlNode;

        var result = new WniosekP1();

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
                    obszarNode = c.FindFirstChildByLocalName("WniosekP1DaneIdentyfikujaceObszar");
                    continue;
                }

                var text = c.InnerText?.Trim();

                if (string.IsNullOrEmpty(text))
                {
                    continue;
                }

                if (name == "liczbaEgzemplarzyMapyDrukowanej")
                {
                    if (int.TryParse(text, out var v))
                    {
                        result.LiczbaEgzemplarzyMapyDrukowanej = v;
                    }
                }
                else if (name == "kolorystykaWydrukuMapy")
                {
                    result.KolorystykaWydrukuMapy =
                        GmlEnumParser.ParseNullable<WniosekP1KolorystykaWydrukuMapy>(text);
                }
                else if (name == "dodatkoweWyjasnienia")
                {
                    result.DodatkoweWyjasnienia = text;
                }
                else if (name == "rodzajMapy")
                {
                    result.RodzajMapy =
                      GmlEnumParser.ParseNullable<WniosekP1RodzajMapy>(text);
                }
                else if (name == "postacMapy")
                {
                    result.PostacMapy =
                      GmlEnumParser.ParseNullable<WniosekP1PostacMapy>(text);
                }
                else if (name == "skalaMapy")
                {
                    result.SkalaMapy =
                      GmlEnumParser.ParseNullable<WniosekP1SkalaMapy>(text);
                }
                else if (name == "formatWydrukuMapy")
                {
                    result.FormatWydrukuMapy =
                      GmlEnumParser.ParseNullable<WniosekP1FormatWydrukuMapy>(text);
                }
            }
        }

        if (obszarNode != null)
        {
            result.DaneIdentyfikujaceObszar = await MessageBus.SendAsync(new WniosekP1DaneIdentyfikujaceObszarNodeQuery(obszarNode));
        }

        return result;
    }
}
