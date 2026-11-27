namespace GUGiK.PZGiK.Gml;

[GmlClass("WniosekP2")]
public class WniosekP2 : WniosekP2346
{
    public WniosekP2()
    {
        WybraneObiekty = [];
    }


    [GmlAttribute("zbiorDanych")]
    public WniosekP2ZbiorDanychEGiB? ZbiorDanych { get; set; }

    [GmlAttribute("wybranyObiekt")]
    public List<WniosekP2WybranyObiektEGiB> WybraneObiekty { get; set; } 

    [GmlAttribute("zakresDzialkiEwidencyjne")]
    public WniosekP2ZakresEGiB? ZakresDzialkiEwidencyjne { get; set; }

    [GmlAttribute("zakresBudynki")]
    public WniosekP2ZakresEGiB? ZakresBudynki { get; set; }

    [GmlAttribute("wnioskodawcaInteres")]
    public WniosekP2WnioskodawcaInteres? WnioskodawcaInteres { get; set; }

    [GmlAttribute("interesPrawnyWynikajacyZ")]
    public string? InteresPrawnyWynikajacyZ { get; set; }

    [GmlAttribute("interesPrawnyWZwiazkuZ")]
    public string? InteresPrawnyWZwiazkuZ { get; set; }
}
