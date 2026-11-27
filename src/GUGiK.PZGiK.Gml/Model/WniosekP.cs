using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace GUGiK.PZGiK.Gml;

public class WniosekP
{
    public WniosekP()
    {
        OkreslenieMaterialow = [];
        SposobyUdostepnienia = [];

        WnioskiP1 = [];
        WnioskiP2 = [];
        WnioskiP3 = [];
        WnioskiP4 = [];
        WnioskiP5 = [];
        WnioskiP6 = [];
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

    [GmlAttribute("okreslenieMaterialow")]
    public List<WniosekPOkreslenieMaterialow> OkreslenieMaterialow { get; set; }

    [GmlAttribute("celPobraniaMaterialow")]
    public WniosekPCelPobraniaMaterialow? CelPobraniaMaterialow { get; set; }

    [GmlAttribute("osobaWyznaczonaDoKontaktu")]
    public OsobaDoKontaktu? OsobaWyznaczonaDoKontaktu { get; set; }

    [GmlAttribute("sposobUdostepnienia")]
    public List<WniosekPSposobUdostepnienia> SposobyUdostepnienia { get; set; }

    [GmlAttribute("wysylkaNaAdresInny")]
    public Adres? WysylkaNaAdresInny { get; set; }

    [GmlAttribute("emailDoWysylki")]
    public string? EmailDoWysylki { get; set; }

    [GmlAttribute("innySposobOdbioru")]
    public string? InnySposobOdbioru { get; set; }

    [GmlAttribute("nosnikWnioskodawcyOdbiorOsobisty")]
    public bool? NosnikWnioskodawcyOdbiorOsobisty { get; set; }

    [GmlAttribute("nosnikWnioskodawcyWskazanyAdres")]
    public bool? NosnikWnioskodawcyWskazanyAdres { get; set; }

    [GmlAttribute("dodatkoweWyjasnienia")]
    public string? DodatkoweWyjasnienia { get; set; }


    [GmlAttribute("wniosekP1")]
    public List<WniosekP1> WnioskiP1 { get; set; }

    [GmlAttribute("wniosekP2")]
    public List<WniosekP2> WnioskiP2 { get; set; }

    [GmlAttribute("wniosekP3")]
    public List<WniosekP3> WnioskiP3 { get; set; }

    [GmlAttribute("wniosekP4")]
    public List<WniosekP4> WnioskiP4 { get; set; }

    [GmlAttribute("wniosekP5")]
    public List<WniosekP5> WnioskiP5 { get; set; }

    [GmlAttribute("wniosekP6")]
    public List<WniosekP6> WnioskiP6 { get; set; }
}
