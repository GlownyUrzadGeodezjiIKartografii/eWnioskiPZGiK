namespace GUGiK.PZGiK.Gml;

public abstract class Osoba : OsobaDoKontaktu
{
    [GmlAttribute("pesel")]
    public string? Pesel { get; set; }
}
