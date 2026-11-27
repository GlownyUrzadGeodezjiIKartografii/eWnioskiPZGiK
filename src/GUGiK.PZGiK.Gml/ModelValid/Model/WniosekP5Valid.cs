namespace GUGiK.PZGiK.Gml;

public sealed class WniosekP5Valid : ClassValid
{
    public ListPropertyValid<WniosekP5KopiaRejestru> KopieRejestrow { get; set; } = new();
    public PropertyValid<WniosekP5ZakresRejestru?> ZakresRejestru { get; set; } = new();
    public ListPropertyValid<WniosekP5KopiaKartoteki> KopieKartotek { get; set; } = new();
    public ListPropertyValid<WniosekP5WykazSkorowidz> WykazySkorowidze { get; set; } = new();
    public ListPropertyValid<WniosekP5PostacMaterialu> PostacMaterialow { get; set; } = new();

    public PropertyValid<WniosekP5WnioskodawcaInteres?> WnioskodawcaInteres { get; set; } = new();
    public PropertyValid<string?> InteresPrawnyWynikajacyZ { get; set; } = new();
    public PropertyValid<string?> InteresPrawnyWZwiazkuZ { get; set; } = new();

    public PropertyValid<WniosekP5DaneIdentyfikujaceObszarValid> DaneIdentyfikujaceObszar { get; set; } = new();
    public PropertyValid<string?> DodatkoweWyjasnienia { get; set; } = new();
}
