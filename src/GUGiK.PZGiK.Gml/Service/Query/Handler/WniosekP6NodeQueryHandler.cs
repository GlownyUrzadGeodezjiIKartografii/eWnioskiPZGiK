using System.Globalization;
using System.Xml;
namespace GUGiK.PZGiK.Gml;

public sealed class WniosekP6NodeQueryHandler
    : BaseQueryHandler, IQueryHandler<WniosekP6NodeQuery, WniosekP6>
{
    public async Task<WniosekP6> Handle(WniosekP6NodeQuery query)
    {
        XmlNode node = query.XmlNode;

        var result = new WniosekP6();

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

                if (name == "inneNiewymienione")
                {
                    result.InneNiewymienione = text;
                }
                else if (name == "liczbaEgzemplarzy")
                {
                    if (int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var v))
                    {
                        result.LiczbaEgzemplarzy = v;
                    }
                }
                else if (name == "dodatkoweWyjasnienia")
                {
                    result.DodatkoweWyjasnienia = text;
                }
                else if (name == "zakresMaterialu")
                {
                    var e = GmlEnumParser.ParseNullable<WniosekP6ZakresMaterialu>(text);

                    if (e.HasValue)
                    {
                        result.ZakresyMaterialow.Add(e.Value);
                    }
                }
                else if (name == "postacMaterialu")
                {
                    var e = GmlEnumParser.ParseNullable<WniosekP6PostacMaterialu>(text);

                    if (e.HasValue)
                    {
                        result.PostacMaterialow.Add(e.Value);
                    }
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
