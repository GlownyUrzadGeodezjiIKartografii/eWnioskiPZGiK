using System.Xml;
namespace GUGiK.PZGiK.Gml;

public sealed class WniosekP4NodeQueryHandler
    : BaseQueryHandler, IQueryHandler<WniosekP4NodeQuery, WniosekP4>
{
    public async Task<WniosekP4> Handle(WniosekP4NodeQuery query)
    {
        XmlNode node = query.XmlNode;

        var result = new WniosekP4();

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

                if (name == "zakresBazy")
                {
                    result.ZakresBazy = GmlEnumParser.ParseNullable<WniosekP4ZakresBazyBDOT500>(text);
                }
                else if (name == "wybranyZbior")
                {
                    var e = GmlEnumParser.ParseNullable<WniosekP4WybranyZbiorDanychBDOT500>(text);

                    if (e.HasValue)
                    {
                        result.WybraneZbiory.Add(e.Value);
                    }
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
