namespace GUGiK.PZGiK.Gml;

public sealed class WniosekP5DaneIdentyfikujaceObszarValid : ClassValid
{
    public PropertyValid<WniosekP5RodzajDanychIdentyfikujacychObszar?> RodzajDanychIdentyfikujacychObszar { get; set; } = new();

    public ListPropertyValid<string> JednostkiPodzialuTerytKraju { get; set; } = new();
    public ListPropertyValid<string> JednostkiPodzialuDlaCelowEGiB { get; set; } = new();
    public PropertyValid<string?> DodatkoweWyjasnienia { get; set; } = new();
}
