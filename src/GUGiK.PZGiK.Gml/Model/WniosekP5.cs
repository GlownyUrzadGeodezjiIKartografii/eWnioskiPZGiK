namespace GUGiK.PZGiK.Gml;

[GmlClass("WniosekP5")]
public class WniosekP5
{
    public WniosekP5()
    {
        KopieRejestrow = [];
        KopieKartotek = [];
        WykazySkorowidze = [];
        PostacMaterialow = [];
    }


    [GmlAttribute("kopiaRejestru")]
    public List<WniosekP5KopiaRejestru> KopieRejestrow { get; set; }

    [GmlAttribute("zakresRejestru")]
    public WniosekP5ZakresRejestru? ZakresRejestru { get; set; }

    [GmlAttribute("kopiaKartoteki")]
    public List<WniosekP5KopiaKartoteki> KopieKartotek { get; set; }

    [GmlAttribute("wykazSkorowidz")]
    public List<WniosekP5WykazSkorowidz> WykazySkorowidze { get; set; }

    [GmlAttribute("postacMaterialu")]
    public List<WniosekP5PostacMaterialu> PostacMaterialow { get; set; }

    [GmlAttribute("wnioskodawcaInteres")]
    public WniosekP5WnioskodawcaInteres? WnioskodawcaInteres { get; set; }

    [GmlAttribute("interesPrawnyWynikajacyZ")]
    public string? InteresPrawnyWynikajacyZ { get; set; }

    [GmlAttribute("interesPrawnyWZwiazkuZ")]
    public string? InteresPrawnyWZwiazkuZ { get; set; }

    [GmlAttribute("daneIdentyfikujaceObszar")]
    public WniosekP5DaneIdentyfikujaceObszar? DaneIdentyfikujaceObszar { get; set; }

    [GmlAttribute("dodatkoweWyjasnienia")]
    public string? DodatkoweWyjasnienia { get; set; }
}
