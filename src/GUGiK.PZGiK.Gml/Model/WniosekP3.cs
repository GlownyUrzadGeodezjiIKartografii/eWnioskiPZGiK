namespace GUGiK.PZGiK.Gml;

[GmlClass("WniosekP3")]
public class WniosekP3 : WniosekP2346
{
    public WniosekP3()
    {
        WybraneKlasy = [];
    }


    [GmlAttribute("zakresBazy")]
    public WniosekP3ZakresBazyGESUT? ZakresBazy { get; set; }

    [GmlAttribute("wybranaKlasa")]
    public List<WniosekP3WybranaKlasaGESUT> WybraneKlasy { get; set; }
}
