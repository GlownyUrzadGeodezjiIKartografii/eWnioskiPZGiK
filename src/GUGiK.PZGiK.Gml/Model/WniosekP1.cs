namespace GUGiK.PZGiK.Gml;

[GmlClass("WniosekP1")]
public class WniosekP1
{
    [GmlAttribute("rodzajMapy")]
    public WniosekP1RodzajMapy? RodzajMapy { get; set; } 

    [GmlAttribute("postacMapy")]
    public WniosekP1PostacMapy? PostacMapy { get; set; }

    [GmlAttribute("liczbaEgzemplarzyMapyDrukowanej")]
    public int? LiczbaEgzemplarzyMapyDrukowanej { get; set; }

    [GmlAttribute("skalaMapy")]
    public WniosekP1SkalaMapy? SkalaMapy { get; set; } 

    [GmlAttribute("formatWydrukuMapy")]
    public WniosekP1FormatWydrukuMapy? FormatWydrukuMapy { get; set; } 

    [GmlAttribute("kolorystykaWydrukuMapy")]
    public WniosekP1KolorystykaWydrukuMapy? KolorystykaWydrukuMapy { get; set; }

    [GmlAttribute("daneIdentyfikujaceObszar")]
    public WniosekP1DaneIdentyfikujaceObszar? DaneIdentyfikujaceObszar { get; set; }

    [GmlAttribute("dodatkoweWyjasnienia")]
    public string? DodatkoweWyjasnienia { get; set; }
}
