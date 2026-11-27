using NetTopologySuite.Geometries;
namespace GUGiK.PZGiK.Gml;

[GmlClass("WniosekP1DaneIdentyfikujaceObszar")]
public class WniosekP1DaneIdentyfikujaceObszar : DaneIdentyfikujaceObszar
{
    [GmlAttribute("rodzajDanychIdentyfikujacychObszar")]
    public WniosekP1RodzajDanychIdentyfikujacychObszar? RodzajDanychIdentyfikujacychObszar { get; set; }

    [GmlAttribute("godloArkuszaMapy")]
    public string? GodloArkuszaMapy { get; set; }
}
