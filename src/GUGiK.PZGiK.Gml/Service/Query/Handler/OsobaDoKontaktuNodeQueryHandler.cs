using System.Xml;
namespace GUGiK.PZGiK.Gml;

public sealed class OsobaDoKontaktuNodeQueryHandler
    : BaseQueryHandler, IQueryHandler<OsobaDoKontaktuNodeQuery, OsobaDoKontaktu>
{
    public Task<OsobaDoKontaktu> Handle(OsobaDoKontaktuNodeQuery query)
    {
        XmlNode node = query.XmlNode;

        var o = new OsobaDoKontaktu();

        var children = node.ChildNodes;

        if (children != null && children.Count > 0)
        {
            for (int i = 0; i < children.Count; i++)
            {
                if (children[i] is not XmlNode c || c.NodeType != XmlNodeType.Element)
                {
                    continue;
                }

                var text = c.InnerText?.Trim();

                if (string.IsNullOrEmpty(text))
                {
                    continue;
                }

                var name = c.LocalName;

                if (name == "imie")
                {
                    o.Imie = text;
                }
                else if (name == "nazwisko")
                {
                    o.Nazwisko = text;
                }
                else if (name == "email")
                {
                    o.Email = text;
                }
                else if (name == "nrTelefonu")
                {
                    o.NrTelefonu = text;
                }
            }
        }

        return Task.FromResult(o);
    }
}
