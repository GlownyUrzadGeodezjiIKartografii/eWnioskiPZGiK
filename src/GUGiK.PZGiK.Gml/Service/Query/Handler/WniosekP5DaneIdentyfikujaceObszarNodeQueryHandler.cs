using System.Xml;
namespace GUGiK.PZGiK.Gml;

public sealed class WniosekP5DaneIdentyfikujaceObszarNodeQueryHandler
    : BaseQueryHandler, IQueryHandler<WniosekP5DaneIdentyfikujaceObszarNodeQuery, WniosekP5DaneIdentyfikujaceObszar>
{
    public Task<WniosekP5DaneIdentyfikujaceObszar> Handle(WniosekP5DaneIdentyfikujaceObszarNodeQuery query)
    {
        XmlNode node = query.XmlNode;

        var o = new WniosekP5DaneIdentyfikujaceObszar();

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

                if (name != "rodzajDanychIdentyfikujacychObszar" && name != "dodatkoweWyjasnienia")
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
                        GmlEnumParser.ParseNullable<WniosekP5RodzajDanychIdentyfikujacychObszar>(text);
                }
                else if (name == "dodatkoweWyjasnienia")
                {
                    o.DodatkoweWyjasnienia = text;
                }
            }
        }

        return Task.FromResult(o);
    }
}
