using NetTopologySuite.Geometries;
namespace GUGiK.PZGiK.Gml;

public class WniosekP5DaneIdentyfikujaceObszar
{
    public WniosekP5DaneIdentyfikujaceObszar()
    {
        JednostkiPodzialuTerytKraju = [];
        JednostkiPodzialuDlaCelowEGiB = [];
    }

    [GmlAttribute("rodzajDanychIdentyfikujacychObszar")]
    public WniosekP5RodzajDanychIdentyfikujacychObszar? RodzajDanychIdentyfikujacychObszar { get; set; }

    [GmlAttribute("jednostkaPodzialuTerytKraju")]
    public List<string> JednostkiPodzialuTerytKraju { get; set; }

    [GmlAttribute("jednostkaPodzialuDlaCelowEGiB")]
    public List<string> JednostkiPodzialuDlaCelowEGiB { get; set; }

    [GmlAttribute("dodatkoweWyjasnienia")]
    public string? DodatkoweWyjasnienia { get; set; }
}
