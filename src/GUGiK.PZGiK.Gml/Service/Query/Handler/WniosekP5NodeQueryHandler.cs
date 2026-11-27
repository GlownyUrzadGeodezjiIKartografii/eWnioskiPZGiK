using System.Xml;
namespace GUGiK.PZGiK.Gml;

public sealed class WniosekP5NodeQueryHandler
    : BaseQueryHandler, IQueryHandler<WniosekP5NodeQuery, WniosekP5>
{
    public async Task<WniosekP5> Handle(WniosekP5NodeQuery query)
    {
        XmlNode node = query.XmlNode;

        var result = new WniosekP5();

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
                    obszarNode = c.FindFirstChildByLocalName("WniosekP5DaneIdentyfikujaceObszar");
                    continue;
                }

                var text = c.InnerText?.Trim();

                if (string.IsNullOrEmpty(text))
                {
                    continue;
                }

                if (name == "zakresRejestru")
                {
                    result.ZakresRejestru = GmlEnumParser.ParseNullable<WniosekP5ZakresRejestru>(text);
                }
                else if (name == "kopiaRejestru")
                {
                    var e = GmlEnumParser.ParseNullable<WniosekP5KopiaRejestru>(text);

                    if (e.HasValue)
                    {
                        result.KopieRejestrow.Add(e.Value);
                    }
                }
                else if (name == "kopiaKartoteki")
                {
                    var e = GmlEnumParser.ParseNullable<WniosekP5KopiaKartoteki>(text);

                    if (e.HasValue)
                    {
                        result.KopieKartotek.Add(e.Value);
                    }
                }
                else if (name == "wykazSkorowidz")
                {
                    var e = GmlEnumParser.ParseNullable<WniosekP5WykazSkorowidz>(text);

                    if (e.HasValue)
                    {
                        result.WykazySkorowidze.Add(e.Value);
                    }
                }
                else if (name == "postacMaterialu")
                {
                    var e = GmlEnumParser.ParseNullable<WniosekP5PostacMaterialu>(text);

                    if (e.HasValue)
                    {
                        result.PostacMaterialow.Add(e.Value);
                    }
                }
                else if (name == "wnioskodawcaInteres")
                {
                    result.WnioskodawcaInteres = GmlEnumParser.ParseNullable<WniosekP5WnioskodawcaInteres>(text);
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

        if(obszarNode != null)
        {
            result.DaneIdentyfikujaceObszar = await MessageBus.SendAsync(new WniosekP5DaneIdentyfikujaceObszarNodeQuery(obszarNode));
        }

        return result;
    }
}
