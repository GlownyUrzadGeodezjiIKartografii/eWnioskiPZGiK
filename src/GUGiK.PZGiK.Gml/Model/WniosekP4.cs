namespace GUGiK.PZGiK.Gml;

[GmlClass("WniosekP4")]
public class WniosekP4 : WniosekP2346
{
    public WniosekP4()
    {
        WybraneZbiory = [];
    }


    [GmlAttribute("zakresBazy")]
    public WniosekP4ZakresBazyBDOT500? ZakresBazy { get; set; }

    [GmlAttribute("wybranyZbior")]
    public List<WniosekP4WybranyZbiorDanychBDOT500> WybraneZbiory { get; set; } 
}
