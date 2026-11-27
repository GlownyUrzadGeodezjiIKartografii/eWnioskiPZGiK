namespace GUGiK.PZGiK.Gml;

public sealed class AdresatWnioskuValid : ClassValid
{
    public PropertyValid<RodzajAdresata?> RodzajAdresata { get; set; } = new();
    public PropertyValid<string?> Teryt { get; set; } = new();
    public PropertyValid<string?> NazwaOrganu { get; set; } = new();
    public PropertyValid<string?> NazwaJednostkiOrganizacyjnej { get; set; } = new();
    public PropertyValid<AdresValid?> Adres { get; set; } = new();
}
