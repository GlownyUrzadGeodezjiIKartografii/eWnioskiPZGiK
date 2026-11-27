namespace GUGiK.PZGiK.Gml;

public sealed class WniosekP3Valid : WniosekP2346Valid
{
    public PropertyValid<WniosekP3ZakresBazyGESUT?> ZakresBazy { get; set; } = new();
    public ListPropertyValid<WniosekP3WybranaKlasaGESUT> WybraneKlasy { get; set; } = new();
}
