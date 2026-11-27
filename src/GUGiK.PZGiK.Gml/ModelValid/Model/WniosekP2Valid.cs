namespace GUGiK.PZGiK.Gml;

public sealed class WniosekP2Valid : WniosekP2346Valid
{
    public PropertyValid<WniosekP2ZbiorDanychEGiB?> ZbiorDanych { get; set; } = new();

    public ListPropertyValid<WniosekP2WybranyObiektEGiB> WybraneObiekty { get; set; } = new() { RequireAllPass = true };

    public PropertyValid<WniosekP2ZakresEGiB?> ZakresDzialkiEwidencyjne { get; set; } = new();
    public PropertyValid<WniosekP2ZakresEGiB?> ZakresBudynki { get; set; } = new();

    public PropertyValid<WniosekP2WnioskodawcaInteres?> WnioskodawcaInteres { get; set; } = new();
    public PropertyValid<string?> InteresPrawnyWynikajacyZ { get; set; } = new();
    public PropertyValid<string?> InteresPrawnyWZwiazkuZ { get; set; } = new();
}
