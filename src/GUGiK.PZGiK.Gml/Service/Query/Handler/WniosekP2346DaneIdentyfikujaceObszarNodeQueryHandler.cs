using System.Globalization;
using System.Xml;
namespace GUGiK.PZGiK.Gml;

public sealed class WniosekP2346DaneIdentyfikujaceObszarNodeQueryHandler
    : BaseQueryHandler, IQueryHandler<WniosekP2346DaneIdentyfikujaceObszarNodeQuery, WniosekP2346DaneIdentyfikujaceObszar>
{
    public Task<WniosekP2346DaneIdentyfikujaceObszar> Handle(WniosekP2346DaneIdentyfikujaceObszarNodeQuery query)
    {
        XmlNode node = query.XmlNode;

        var o = new WniosekP2346DaneIdentyfikujaceObszar();

        DaneIdentyfikujaceObszarMapper.MapBase(node, o);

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

                if (name != "rodzajDanychIdentyfikujacychObszar" && name != "liczbaZalacznikowGraficznych")
                {
                    continue;
                }

                var text = c.InnerText?.Trim();

                if (string.IsNullOrEmpty(text))
                {
                    continue;
                }

                if (name == "rodzajDanychIdentyfikujacychObszar")
                {
                    o.RodzajDanychIdentyfikujacychObszar =
                        GmlEnumParser.ParseNullable<WniosekP2346RodzajDanychIdentyfikujacychObszar>(text);
                }
                else if (name == "liczbaZalacznikowGraficznych")
                {
                    if (int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var res))
                    {
                        o.LiczbaZalacznikowGraficznych = res;
                    }
                }
            }
        }

        return Task.FromResult(o);
    }
}
