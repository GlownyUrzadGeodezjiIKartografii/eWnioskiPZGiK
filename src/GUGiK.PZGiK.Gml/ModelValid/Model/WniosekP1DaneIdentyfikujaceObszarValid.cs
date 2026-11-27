using NetTopologySuite.Geometries;

namespace GUGiK.PZGiK.Gml;

public sealed class WniosekP1DaneIdentyfikujaceObszarValid : DaneIdentyfikujaceObszarValid
{
    public PropertyValid<WniosekP1RodzajDanychIdentyfikujacychObszar?> RodzajDanychIdentyfikujacychObszar { get; set; } = new();
    public PropertyValid<string> GodloArkuszaMapy { get; set; } = new();
}
