namespace GUGiK.PZGiK.Gml;

[GmlClass("AdresatWniosku")]
public class AdresatWniosku
{
    [GmlAttribute("rodzajAdresata")]
    public RodzajAdresata? RodzajAdresata { get; set; }

    [GmlAttribute("teryt")]
    public string? Teryt { get; set; }

    [GmlAttribute("nazwaOrganu")]
    public string? NazwaOrganu { get; set; }

    [GmlAttribute("nazwaJednostkiOrganizacyjnej")]
    public string? NazwaJednostkiOrganizacyjnej { get; set; }

    [GmlAttribute("adres")]
    public Adres? Adres { get; set; }
}
