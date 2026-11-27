namespace GUGiK.PZGiK.Gml;

public sealed class WniosekP1Valid : ClassValid
{
    public PropertyValid<WniosekP1RodzajMapy?> RodzajMapy { get; set; } = new();
    public PropertyValid<WniosekP1PostacMapy?> PostacMapy { get; set; } = new();
    public PropertyValid<int?> LiczbaEgzemplarzyMapyDrukowanej { get; set; } = new();
    public PropertyValid<WniosekP1SkalaMapy?> SkalaMapy { get; set; } = new();
    public PropertyValid<WniosekP1FormatWydrukuMapy?> FormatWydrukuMapy { get; set; } = new();
    public PropertyValid<WniosekP1KolorystykaWydrukuMapy?> KolorystykaWydrukuMapy { get; set; } = new();
    public PropertyValid<WniosekP1DaneIdentyfikujaceObszarValid> DaneIdentyfikujaceObszar { get; set; } = new();
    public PropertyValid<string?> DodatkoweWyjasnienia { get; set; } = new();
}
