using NetTopologySuite.Geometries;

namespace GUGiK.PZGiK.Gml;

public sealed class WniosekP2346DaneIdentyfikujaceObszarValid : DaneIdentyfikujaceObszarValid
{
    public PropertyValid<WniosekP2346RodzajDanychIdentyfikujacychObszar?> RodzajDanychIdentyfikujacychObszar { get; set; } = new();
}
