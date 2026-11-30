using NetTopologySuite.Geometries;
namespace GUGiK.PZGiK.Gml;

public abstract class DaneIdentyfikujaceObszar 
{
    protected DaneIdentyfikujaceObszar()
    {
        JednostkiPodzialuTerytKraju = [];
        JednostkiPodzialuDlaCelowEGiB = [];
    }

    /// <summary>
    /// USTAWA z dnia 24 lipca 1998 r. o wprowadzeniu zasadniczego trójstopniowego podziału terytorialnego państwa
    /// Art. 1. 1. Z dniem 1 stycznia 1999 r. wprowadza się zasadniczy trójstopniowy podział terytorialny państwa.
    /// 2. Jednostkami zasadniczego trójstopniowego podziału terytorialnego państwa są:
    /// gminy,
    /// powiaty i
    /// województwa. 
    /// </summary>
    [GmlAttribute("jednostkaPodzialuTerytKraju")]
    public List<string> JednostkiPodzialuTerytKraju { get; set; }

    /// <summary>
    /// Rozporządzenie w sprawie EGiB
    /// § 4. Jednostkami powierzchniowymi podziału kraju dla celów ewidencji są:
    /// jednostka ewidencyjna;
    /// obręb ewidencyjny;
    /// działka ewidencyjna.
    /// </summary>
    [GmlAttribute("jednostkaPodzialuDlaCelowEGiB")]
    public List<string> JednostkiPodzialuDlaCelowEGiB { get; set; }

    [GmlAttribute("wspolrzedneWielokataWUkl2000")]
    public MultiPolygon? WspolrzedneWielokataWUkl2000 { get; set; }

    [GmlAttribute("wspolrzedneWielokataWUklInnym")]
    public MultiPolygon? WspolrzedneWielokataWUklInnym { get; set; }

    [GmlAttribute("wspolrzedneWielokataWUklInnymLiczbaZalacznikow")]
    public int? WspolrzedneWielokataWUklInnymLiczbaZalacznikow { get; set; }

    [GmlAttribute("wspolrzedneWielokataWUklInnymOpis")]
    public string? WspolrzedneWielokataWUklInnymOpis { get; set; }

    [GmlAttribute("liczbaZalacznikowGraficznych")]
    public int? LiczbaZalacznikowGraficznych { get; set; }

    [GmlAttribute("obszarOkreslonyWektorowoWUkl2000")]
    public MultiPolygon? ObszarOkreslonyWektorowoWUkl2000 { get; set; }

    [GmlAttribute("obszarOkreslonyWektorowoWUklInnym")]
    public MultiPolygon? ObszarOkreslonyWektorowoWUklInnym { get; set; }

    [GmlAttribute("obszarOkreslonyWektorowoWUklInnymLiczbaZalacznikow")]
    public int? ObszarOkreslonyWektorowoWUklInnymLiczbaZalacznikow { get; set; }

    [GmlAttribute("obszarOkreslonyWektorowoWUklInnymOpis")]
    public string? ObszarOkreslonyWektorowoWUklInnymOpis { get; set; }
}
