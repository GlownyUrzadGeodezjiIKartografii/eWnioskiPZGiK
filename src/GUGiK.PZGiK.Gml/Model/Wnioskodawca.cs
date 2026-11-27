using System.Text.Json.Serialization;

namespace GUGiK.PZGiK.Gml;

[GmlClass("Wnioskodawca")]
public class Wnioskodawca : Osoba
{
    [GmlAttribute("nazwa")]
    public string? Nazwa { get; set; }

    [GmlAttribute("regon")]
    public string? Regon { get; set; }

    [GmlAttribute("rodzajWnioskodawcy")]
    public RodzajWnioskodawcy? RodzajWnioskodawcy { get; set; }

    [GmlAttribute("adres")]
    public Adres? Adres { get; set; }
}
