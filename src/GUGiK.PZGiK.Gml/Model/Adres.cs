namespace GUGiK.PZGiK.Gml;

[GmlClass("Adres")]
public class Adres
{
    [GmlAttribute("miejscowosc")]
    public string? Miejscowosc { get; set; }

    [GmlAttribute("kodPocztowy")]
    public string? KodPocztowy { get; set; }

    [GmlAttribute("ulica")]
    public string? Ulica { get; set; }

    [GmlAttribute("numerBudynku")]
    public string? NumerBudynku { get; set; }

    [GmlAttribute("numerLokalu")]
    public string? NumerLokalu { get; set; }

    [GmlAttribute("eDoreczenie")]
    public string? EDoreczenie { get; set; }
}
