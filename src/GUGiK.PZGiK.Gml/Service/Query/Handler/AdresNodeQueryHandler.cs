using System.Xml;
namespace GUGiK.PZGiK.Gml
{
    public sealed class AdresNodeQueryHandler
        : BaseQueryHandler, IQueryHandler<AdresNodeQuery, Adres>
    {
        public Task<Adres> Handle(AdresNodeQuery query)
        {
            XmlNode node = query.XmlNode;

            var adres = new Adres();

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

                    if (name == "miejscowosc")
                    {
                        adres.Miejscowosc = text;
                    }
                    else if (name == "kodPocztowy")
                    {
                        adres.KodPocztowy = text;
                    }
                    else if (name == "ulica")
                    {
                        adres.Ulica = text;
                    }
                    else if (name == "numerBudynku")
                    {
                        adres.NumerBudynku = text;
                    }
                    else if (name == "numerLokalu")
                    {
                        adres.NumerLokalu = text;
                    }
                    else if (name == "eDoreczenie")
                    {
                        adres.EDoreczenie = text;
                    }
                }
            }

            return Task.FromResult(adres);
        }
    }
}
