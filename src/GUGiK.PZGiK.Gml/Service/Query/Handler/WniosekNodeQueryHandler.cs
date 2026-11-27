using System.Xml;
namespace GUGiK.PZGiK.Gml;

public sealed class WniosekNodeQueryHandler
    : BaseQueryHandler, IQueryHandler<WniosekNodeQuery, Wniosek>
{
    public async Task<Wniosek> Handle(WniosekNodeQuery query)
    {
        if (query == null || query.XmlNode == null)
        {
            return null!;
        }

        XmlNode node = query.XmlNode;

        var result = new Wniosek();

        XmlNode? wniosekPNode = null;
        XmlNode? wniosekEgiBNode = null;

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
                if (name == "wewnetrznyId")
                {
                    result.WewnetrznyId = c.GetTextByLocalName("wewnetrznyId");
                }
                else if (name == "wniosekP")
                {
                    wniosekPNode = c.FindFirstChildByLocalName("WniosekP");
                }
                else if (name == "wniosekEGiB")
                {
                    wniosekEgiBNode = c.FindFirstChildByLocalName("WniosekEGiB");
                }
            }
        }

        if (wniosekPNode != null)
        {
            result.WniosekP = await MessageBus.SendAsync(new WniosekPNodeQuery(wniosekPNode));
        }

        if (wniosekEgiBNode != null)
        {
            result.WniosekEGiB = await MessageBus.SendAsync(new WniosekEGiBNodeQuery(wniosekEgiBNode));
        }

        return result;
    }
}
