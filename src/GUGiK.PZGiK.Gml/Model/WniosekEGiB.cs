using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace GUGiK.PZGiK.Gml;

[GmlClass("WniosekEGiB")]
public partial class WniosekEGiB
{
    public WniosekEGiB()
    {
        PrzedmiotyWniosku = [];
        PostacDokumentow = [];
        SposobyOdbioru = [];
    }

    public long? Uid { get; set; }

    [GmlAttribute("wnioskodawca")]
    public Wnioskodawca? Wnioskodawca { get; set; }

    [GmlAttribute("oznaczenieWniosku")]
    public string? OznaczenieWniosku { get; set; }

    [GmlAttribute("data")]
    public DateOnly? Data { get; set; }

    [GmlAttribute("adresatWniosku")]
    public AdresatWniosku? AdresatWniosku { get; set; }

    [GmlAttribute("oznaczenieKancelaryjne")]
    public string? OznaczenieKancelaryjne { get; set; }

    [GmlAttribute("przedmiotWniosku")]
    public List<WniosekEGiBPrzedmiotWniosku> PrzedmiotyWniosku { get; set; }

    [GmlAttribute("daneIdentyfikujaceNieruchomosc")]
    public WniosekEGiBDaneIdentyfikujaceNieruchomosc? DaneIdentyfikujaceNieruchomosc { get; set; }

    [GmlAttribute("wnioskodawcaInteres")]
    public WniosekEGiBWnioskodawcaInteres? WnioskodawcaInteres { get; set; }

    [GmlAttribute("interesPrawnyWynikajacyZ")]
    public string? InteresPrawnyWynikajacyZ { get; set; }

    [GmlAttribute("interesPrawnyWZwiazkuZ")]
    public string? InteresPrawnyWZwiazkuZ { get; set; }

    [GmlAttribute("osobaWyznaczonaDoKontaktu")]
    public OsobaDoKontaktu? OsobaWyznaczonaDoKontaktu { get; set; }

    [GmlAttribute("postacDokumentu")]
    public List<WniosekEGiBPostacDokumentu> PostacDokumentow { get; set; }

    [GmlAttribute("sposobOdbioru")]
    public List<WniosekEGiBSposobOdbioru> SposobyOdbioru { get; set; }

    [GmlAttribute("wysylkaNaAdresInny")]
    public Adres? WysylkaNaAdresInny { get; set; }

    [GmlAttribute("innySposobOdbioru")]
    public string? InnySposobOdbioru { get; set; }

    [GmlAttribute("dodatkoweWyjasnienia")]
    public string? DodatkoweWyjasnienia { get; set; }
}
