namespace GUGiK.PZGiK.Gml;

public sealed class WniosekP4Valid : WniosekP2346Valid
{
    public PropertyValid<WniosekP4ZakresBazyBDOT500?> ZakresBazy { get; set; } = new();
    public ListPropertyValid<WniosekP4WybranyZbiorDanychBDOT500> WybraneZbiory { get; set; } = new();
}
