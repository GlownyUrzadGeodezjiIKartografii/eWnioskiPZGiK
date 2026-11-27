using System.Xml;

namespace GUGiK.PZGiK.Gml;

public sealed class WniosekPNodeQueryHandler
    : BaseQueryHandler, IQueryHandler<WniosekPNodeQuery, WniosekP>
{
    public async Task<WniosekP> Handle(WniosekPNodeQuery query)
    {
        if (query == null || query.XmlNode == null)
        {
            return null!;
        }

        XmlNode node = query.XmlNode;

        var result = new WniosekP();

        XmlNode? wnioskodawcaNode = null;
        XmlNode? adresatNode = null;
        XmlNode? kontaktNode = null;
        XmlNode? wysylkaAdresNode = null;

        var p1Nodes = new List<XmlNode>();
        var p2Nodes = new List<XmlNode>();
        var p3Nodes = new List<XmlNode>();
        var p4Nodes = new List<XmlNode>();
        var p5Nodes = new List<XmlNode>();
        var p6Nodes = new List<XmlNode>();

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

                if (name == "wnioskodawca")
                {
                    wnioskodawcaNode = c.FindFirstChildByLocalName("Wnioskodawca");
                    continue;
                }

                if (name == "adresatWniosku")
                {
                    adresatNode = c.FindFirstChildByLocalName("AdresatWniosku");
                    continue;
                }

                if (name == "osobaWyznaczonaDoKontaktu")
                {
                    kontaktNode = c.FindFirstChildByLocalName("OsobaDoKontaktu");
                    continue;
                }

                if (name == "wysylkaNaAdresInny")
                {
                    wysylkaAdresNode = c.FindFirstChildByLocalName("Adres");
                    continue;
                }

                if (name == "wniosekP1")
                {
                    var inner = c.FindFirstChildByLocalName("WniosekP1");

                    if (inner != null)
                    {
                        p1Nodes.Add(inner);
                    }

                    continue;
                }

                if (name == "wniosekP2")
                {
                    var inner = c.FindFirstChildByLocalName("WniosekP2");

                    if (inner != null)
                    {
                        p2Nodes.Add(inner);
                    }

                    continue;
                }

                if (name == "wniosekP3")
                {
                    var inner = c.FindFirstChildByLocalName("WniosekP3");

                    if (inner != null)
                    {
                        p3Nodes.Add(inner);
                    }

                    continue;
                }

                if (name == "wniosekP4")
                {
                    var inner = c.FindFirstChildByLocalName("WniosekP4");

                    if (inner != null)
                    {
                        p4Nodes.Add(inner);
                    }

                    continue;
                }

                if (name == "wniosekP5")
                {
                    var inner = c.FindFirstChildByLocalName("WniosekP5");

                    if (inner != null)
                    {
                        p5Nodes.Add(inner);
                    }

                    continue;
                }

                if (name == "wniosekP6")
                {
                    var inner = c.FindFirstChildByLocalName("WniosekP6");

                    if (inner != null)
                    {
                        p6Nodes.Add(inner);
                    }

                    continue;
                }

                var text = c.InnerText?.Trim();

                if (string.IsNullOrEmpty(text))
                {
                    continue;
                }

                if (name == "oznaczenieWniosku")
                {
                    result.OznaczenieWniosku = text;
                }
                else if (name == "oznaczenieKancelaryjne")
                {
                    result.OznaczenieKancelaryjne = text;
                }
                else if (name == "data")
                {
                    result.Data = XmlValueParser.DateOnlyOrNull(text);
                }
                else if (name == "dodatkoweWyjasnienia")
                {
                    result.DodatkoweWyjasnienia = text;
                }
                else if (name == "celPobraniaMaterialow")
                {
                    result.CelPobraniaMaterialow = GmlEnumParser.ParseNullable<WniosekPCelPobraniaMaterialow>(text);
                }
                else if (name == "sposobUdostepnienia")
                {
                    var e = GmlEnumParser.ParseNullable<WniosekPSposobUdostepnienia>(text);

                    if (e.HasValue)
                    {
                        result.SposobyUdostepnienia.Add(e.Value);
                    }
                }
                else if(name == "emailDoWysylki")
                {
                    result.EmailDoWysylki = text;
                }
                else if (name == "innySposobOdbioru")
                {
                    result.InnySposobOdbioru = text;
                }
                else if (name == "nosnikWnioskodawcyOdbiorOsobisty")
                {
                    result.NosnikWnioskodawcyOdbiorOsobisty = GmlBoolParser.ParseNullable(text);
                }
                else if (name == "nosnikWnioskodawcyWskazanyAdres")
                {
                    result.NosnikWnioskodawcyWskazanyAdres = GmlBoolParser.ParseNullable(text);
                }
                else if (name == "okreslenieMaterialow")
                {
                    var e = GmlEnumParser.ParseNullable<WniosekPOkreslenieMaterialow>(text);

                    if (e.HasValue)
                    {
                        result.OkreslenieMaterialow.Add(e.Value);
                    }
                }
            }
        }

        if (wnioskodawcaNode != null)
        {
            result.Wnioskodawca = await MessageBus.SendAsync(new WnioskodawcaNodeQuery(wnioskodawcaNode));
        }

        if (adresatNode != null)
        {
            result.AdresatWniosku = await MessageBus.SendAsync(new AdresatWnioskuNodeQuery(adresatNode));
        }

        if (kontaktNode != null)
        {
            result.OsobaWyznaczonaDoKontaktu = await MessageBus.SendAsync(new OsobaDoKontaktuNodeQuery(kontaktNode));
        }

        if (wysylkaAdresNode != null)
        {
            result.WysylkaNaAdresInny = await MessageBus.SendAsync(new AdresNodeQuery(wysylkaAdresNode));
        }

        for (int i = 0; i < p1Nodes.Count; i++)
        {
            var wniosekP1 = await MessageBus.SendAsync(new WniosekP1NodeQuery(p1Nodes[i]));

            if (wniosekP1 != null)
            {
                result.WnioskiP1.Add(wniosekP1);
            }
        }

        for (int i = 0; i < p2Nodes.Count; i++)
        {
            var wniosekP2 = await MessageBus.SendAsync(new WniosekP2NodeQuery(p2Nodes[i]));

            if (wniosekP2 != null)
            {
                result.WnioskiP2.Add(wniosekP2);
            }
        }

        for (int i = 0; i < p3Nodes.Count; i++)
        {
            var wniosekP3 = await MessageBus.SendAsync(new WniosekP3NodeQuery(p3Nodes[i]));

            if (wniosekP3 != null)
            {
                result.WnioskiP3.Add(wniosekP3);
            }
        }

        for (int i = 0; i < p4Nodes.Count; i++)
        {
            var wniosekP4 = await MessageBus.SendAsync(new WniosekP4NodeQuery(p4Nodes[i]));

            if (wniosekP4 != null)
            {
                result.WnioskiP4.Add(wniosekP4);
            }
        }

        for (int i = 0; i < p5Nodes.Count; i++)
        {
            var wniosekP5 = await MessageBus.SendAsync(new WniosekP5NodeQuery(p5Nodes[i]));

            if (wniosekP5 != null)
            {
                result.WnioskiP5.Add(wniosekP5);
            }
        }

        for (int i = 0; i < p6Nodes.Count; i++)
        {
            var wniosekP6 = await MessageBus.SendAsync(new WniosekP6NodeQuery(p6Nodes[i]));

            if (wniosekP6 != null)
            {
                result.WnioskiP6.Add(wniosekP6);
            }
        }

        return result;
    }
}
