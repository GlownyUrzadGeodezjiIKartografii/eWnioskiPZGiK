namespace GUGiK.PZGiK.Gml;

[GmlClass("OsobaDoKontaktu")]
public class OsobaDoKontaktu
{
    [GmlAttribute("imie")]
    public string? Imie { get; set; }

    [GmlAttribute("nazwisko")]
    public string? Nazwisko { get; set; }

    [GmlAttribute("email")]
    public string? Email { get; set; }

    [GmlAttribute("nrTelefonu")]
    public string? NrTelefonu { get; set; }
}
