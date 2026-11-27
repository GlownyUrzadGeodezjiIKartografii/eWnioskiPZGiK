using System.Xml;
namespace GUGiK.PZGiK.Gml;

public sealed class WniosekP3NodeQueryHandler
    : BaseQueryHandler, IQueryHandler<WniosekP3NodeQuery, WniosekP3>
{
    public async Task<WniosekP3> Handle(WniosekP3NodeQuery query)
    {
        XmlNode node = query.XmlNode;

        var result = new WniosekP3();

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
                    result.ZakresBazy = GmlEnumParser.ParseNullable<WniosekP3ZakresBazyGESUT>(text);
                }
                else if (name == "wybranaKlasa")
                {
                    var e = GmlEnumParser.ParseNullable<WniosekP3WybranaKlasaGESUT>(text);

                    if (e.HasValue)
                    {
                        result.WybraneKlasy.Add(e.Value);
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
