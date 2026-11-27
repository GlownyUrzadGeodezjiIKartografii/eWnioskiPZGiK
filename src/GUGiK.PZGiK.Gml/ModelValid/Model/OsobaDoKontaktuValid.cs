namespace GUGiK.PZGiK.Gml;

public class OsobaDoKontaktuValid : ClassValid
{
    public PropertyValid<string?> Imie { get; set; } = new();
    public PropertyValid<string?> Nazwisko { get; set; } = new();
    public PropertyValid<string?> Email { get; set; } = new();
    public PropertyValid<string?> NrTelefonu { get; set; } = new();
}
