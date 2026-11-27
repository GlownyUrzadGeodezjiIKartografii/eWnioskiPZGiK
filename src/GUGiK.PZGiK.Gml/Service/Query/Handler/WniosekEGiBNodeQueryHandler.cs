using System.Globalization;
using System.Xml;
namespace GUGiK.PZGiK.Gml;

public sealed class WniosekEGiBNodeQueryHandler
    : BaseQueryHandler, IQueryHandler<WniosekEGiBNodeQuery, WniosekEGiB>
{
    public async Task<WniosekEGiB> Handle(WniosekEGiBNodeQuery query)
    {
        XmlNode node = query.XmlNode;

        var result = new WniosekEGiB();

        XmlNode? wnioskodawcaNode = null;
        XmlNode? adresatNode = null;
        XmlNode? kontaktNode = null;
        XmlNode? wysylkaAdresNode = null;
        XmlNode? nierNode = null;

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

                if (name == "daneIdentyfikujaceNieruchomosc")
                {
                    nierNode = c.FindFirstChildByLocalName("WniosekEGiBDaneIdentyfikujaceNieruchomosc");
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
                    if (DateOnly.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out var d))
                    {
                        result.Data = d;
                    }
                }
                else if (name == "dodatkoweWyjasnienia")
                {
                    result.DodatkoweWyjasnienia = text;
                }
                else if (name == "wnioskodawcaInteres")
                {
                    result.WnioskodawcaInteres = GmlEnumParser.ParseNullable<WniosekEGiBWnioskodawcaInteres>(text);
                }
                else if (name == "interesPrawnyWynikajacyZ")
                {
                    result.InteresPrawnyWynikajacyZ = text;
                }
                else if (name == "interesPrawnyWZwiazkuZ")
                {
                    result.InteresPrawnyWZwiazkuZ = text;
                }
                else if (name == "sposobOdbioru")
                {
                    var e = GmlEnumParser.ParseNullable<WniosekEGiBSposobOdbioru>(text);

                    if (e.HasValue)
                    {
                        result.SposobyOdbioru.Add(e.Value);
                    }
                }
                else if (name == "innySposobOdbioru")
                {
                    result.InnySposobOdbioru = text;
                }
                else if (name == "przedmiotWniosku")
                {
                    var e = GmlEnumParser.ParseNullable<WniosekEGiBPrzedmiotWniosku>(text);

                    if (e.HasValue)
                    {
                        result.PrzedmiotyWniosku.Add(e.Value);
                    }
                }
                else if (name == "postacDokumentu")
                {
                    var e = GmlEnumParser.ParseNullable<WniosekEGiBPostacDokumentu>(text);

                    if (e.HasValue)
                    {
                        result.PostacDokumentow.Add(e.Value);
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

        if (nierNode != null)
        {
            result.DaneIdentyfikujaceNieruchomosc = await MessageBus.SendAsync(new WniosekEGiBDaneIdentyfikujaceNieruchomoscNodeQuery(nierNode));
        }

        return result;
    }
}
