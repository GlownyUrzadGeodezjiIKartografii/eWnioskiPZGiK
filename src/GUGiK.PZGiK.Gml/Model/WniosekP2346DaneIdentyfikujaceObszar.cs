using NetTopologySuite.Geometries;
namespace GUGiK.PZGiK.Gml;

[GmlClass("WniosekP2346DaneIdentyfikujaceObszar")]
public class WniosekP2346DaneIdentyfikujaceObszar : DaneIdentyfikujaceObszar
{
    [GmlAttribute("rodzajDanychIdentyfikujacychObszar")]
    public WniosekP2346RodzajDanychIdentyfikujacychObszar? RodzajDanychIdentyfikujacychObszar { get; set; }
}
