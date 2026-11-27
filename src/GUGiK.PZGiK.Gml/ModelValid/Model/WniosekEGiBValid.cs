namespace GUGiK.PZGiK.Gml;

public sealed class WniosekEGiBValid : ClassValid
{
    public PropertyValid<WnioskodawcaValid?> Wnioskodawca { get; set; } = new();
    public PropertyValid<string?> OznaczenieWniosku { get; set; } = new();
    public PropertyValid<DateOnly?> Data { get; set; } = new();
    public PropertyValid<AdresatWnioskuValid?> AdresatWniosku { get; set; } = new();
    public PropertyValid<string?> OznaczenieKancelaryjne { get; set; } = new();

    public ListPropertyValid<WniosekEGiBPrzedmiotWniosku> PrzedmiotyWniosku { get; set; } = new();

    public PropertyValid<WniosekEGiBDaneIdentyfikujaceNieruchomoscValid?> DaneIdentyfikujaceNieruchomosc { get; set; } = new();
    public PropertyValid<WniosekEGiBWnioskodawcaInteres?> WnioskodawcaInteres { get; set; } = new();
    public PropertyValid<string?> InteresPrawnyWynikajacyZ { get; set; } = new();
    public PropertyValid<string?> InteresPrawnyWZwiazkuZ { get; set; } = new();
    public PropertyValid<OsobaDoKontaktuValid?> OsobaWyznaczonaDoKontaktu { get; set; } = new();

    public ListPropertyValid<WniosekEGiBPostacDokumentu> PostacDokumentow { get; set; } = new();

    public ListPropertyValid<WniosekEGiBSposobOdbioru> SposobyOdbioru { get; set; } = new();
    public PropertyValid<AdresValid?> WysylkaNaAdresInny { get; set; } = new();
    public PropertyValid<string?> InnySposobOdbioru { get; set; } = new();
    public PropertyValid<string?> DodatkoweWyjasnienia { get; set; } = new();

    public void SetCzyWlasicicelLubWladajacy()
    {
        if(Wnioskodawca == null || Wnioskodawca.Value == null)
        {
            return;
        }    

        if(WnioskodawcaInteres.Value == WniosekEGiBWnioskodawcaInteres.WlascicielLubWladajacy)
        {
            Wnioskodawca.Value.CzyWlascicielLubWladajacy = true;
        }
        else
        {
            Wnioskodawca.Value.CzyWlascicielLubWladajacy= false;
        }
    }
}
