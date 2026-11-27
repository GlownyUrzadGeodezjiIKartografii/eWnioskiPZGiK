using System.Globalization;
using System.Xml;
namespace GUGiK.PZGiK.Gml;

public sealed class WniosekP1DaneIdentyfikujaceObszarNodeQueryHandler
    : BaseQueryHandler, IQueryHandler<WniosekP1DaneIdentyfikujaceObszarNodeQuery, WniosekP1DaneIdentyfikujaceObszar>
{
    public Task<WniosekP1DaneIdentyfikujaceObszar> Handle(WniosekP1DaneIdentyfikujaceObszarNodeQuery query)
    {
        XmlNode node = query.XmlNode;

        var o = new WniosekP1DaneIdentyfikujaceObszar();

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

                if (name != "rodzajDanychIdentyfikujacychObszar" &&
                    name != "godloArkuszaMapy" &&
                    name != "liczbaZalacznikowGraficznych")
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
                        GmlEnumParser.ParseNullable<WniosekP1RodzajDanychIdentyfikujacychObszar>(text);
                }
                else if (name == "godloArkuszaMapy")
                {
                    o.GodloArkuszaMapy = text;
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
