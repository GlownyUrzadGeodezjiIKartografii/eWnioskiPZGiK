namespace GUGiK.PZGiK.Gml;

public sealed class AdresValid : ClassValid
{
    public PropertyValid<string?> Miejscowosc { get; set; } = new();
    public PropertyValid<string?> KodPocztowy { get; set; } = new();
    public PropertyValid<string?> Ulica { get; set; } = new();
    public PropertyValid<string?> NumerBudynku { get; set; } = new();
    public PropertyValid<string?> NumerLokalu { get; set; } = new();
    public PropertyValid<string?> EDoreczenie { get; set; } = new();
}
