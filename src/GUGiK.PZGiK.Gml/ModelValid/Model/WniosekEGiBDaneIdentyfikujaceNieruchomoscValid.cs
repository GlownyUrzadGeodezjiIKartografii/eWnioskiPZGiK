namespace GUGiK.PZGiK.Gml;

public sealed class WniosekEGiBDaneIdentyfikujaceNieruchomoscValid : ClassValid
{
    public PropertyValid<string?> Powiat { get; set; } = new();
    public PropertyValid<string?> Gmina { get; set; } = new();
    public PropertyValid<string?> Obreb { get; set; } = new();
    public PropertyValid<AdresValid?> Adres { get; set; } = new();

    public PropertyValid<string?> NrJednostkiRejestrowej { get; set; } = new();

    public ListPropertyValid<string?> NumeryDzialekEwidencyjnych { get; set; } = new();
    public ListPropertyValid<string?> NumeryBudynkow { get; set; } = new();
    public ListPropertyValid<string?> NumeryLokali { get; set; } = new();
    public ListPropertyValid<string?> NumeryKw { get; set; } = new();
}
