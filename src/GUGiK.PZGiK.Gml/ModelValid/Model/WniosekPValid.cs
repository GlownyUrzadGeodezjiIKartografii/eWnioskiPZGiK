namespace GUGiK.PZGiK.Gml;

public sealed class WniosekPValid : ClassValid
{
    public PropertyValid<WnioskodawcaValid?> Wnioskodawca { get; set; } = new();
    public PropertyValid<string?> OznaczenieWniosku { get; set; } = new();
    public PropertyValid<DateOnly?> Data { get; set; } = new();
    public PropertyValid<AdresatWnioskuValid?> AdresatWniosku { get; set; } = new();
    public PropertyValid<string?> OznaczenieKancelaryjne { get; set; } = new();
    public ListPropertyValid<WniosekPOkreslenieMaterialow> OkreslenieMaterialow { get; set; } = new() { RequireAllPass = true };
    public PropertyValid<WniosekPCelPobraniaMaterialow?> CelPobraniaMaterialow { get; set; } = new();
    public PropertyValid<OsobaDoKontaktuValid?> OsobaWyznaczonaDoKontaktu { get; set; } = new();
    public ListPropertyValid<WniosekPSposobUdostepnienia> SposobyUdostepnienia { get; set; } = new() { RequireAllPass = true };
    public PropertyValid<AdresValid?> WysylkaNaAdresInny { get; set; } = new();
    public PropertyValid<string?> EmailDoWysylki { get; set; } = new();
    public PropertyValid<string?> InnySposobOdbioru { get; set; } = new();
    public PropertyValid<bool?> NosnikWnioskodawcyOdbiorOsobisty { get; set; } = new();
    public PropertyValid<bool?> NosnikWnioskodawcyWskazanyAdres { get; set; } = new();
    public PropertyValid<string?> DodatkoweWyjasnienia { get; set; } = new();

    public ListPropertyValid<WniosekP1Valid> WnioskiP1 { get; set; } = new();
    public ListPropertyValid<WniosekP2Valid> WnioskiP2 { get; set; } = new();
    public ListPropertyValid<WniosekP3Valid> WnioskiP3 { get; set; } = new();
    public ListPropertyValid<WniosekP4Valid> WnioskiP4 { get; set; } = new();
    public ListPropertyValid<WniosekP5Valid> WnioskiP5 { get; set; } = new();
    public ListPropertyValid<WniosekP6Valid> WnioskiP6 { get; set; } = new();
}
