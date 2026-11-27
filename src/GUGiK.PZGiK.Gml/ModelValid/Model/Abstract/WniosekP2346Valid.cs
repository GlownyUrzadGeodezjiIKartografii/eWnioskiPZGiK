namespace GUGiK.PZGiK.Gml;

public abstract class WniosekP2346Valid : ClassValid
{
    public PropertyValid<WniosekP2346DaneIdentyfikujaceObszarValid> DaneIdentyfikujaceObszar { get; set; } = new();
    public PropertyValid<string?> DodatkoweWyjasnienia { get; set; } = new();
}
