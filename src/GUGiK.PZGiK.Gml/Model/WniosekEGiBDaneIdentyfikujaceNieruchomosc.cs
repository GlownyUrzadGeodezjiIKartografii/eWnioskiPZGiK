namespace GUGiK.PZGiK.Gml;

[GmlClass("WniosekEGiBDaneIdentyfikujaceNieruchomosc")]
public class WniosekEGiBDaneIdentyfikujaceNieruchomosc
{
    public WniosekEGiBDaneIdentyfikujaceNieruchomosc()
    {
        NumeryDzialekEwidencyjnych = [];
        NumeryBudynkow = [];
        NumeryLokali = [];
        NumeryKw = [];
    }


    [GmlAttribute("powiat")]
    public string? Powiat { get; set; }

    [GmlAttribute("gmina")]
    public string? Gmina { get; set; }

    [GmlAttribute("obreb")]
    public string? Obreb { get; set; }

    [GmlAttribute("adres")]
    public Adres? Adres { get; set; }


    [GmlAttribute("nrJednostkiRejestrowej")]
    public string? NrJednostkiRejestrowej { get; set; } 

    [GmlAttribute("numerDzialkiEwidencyjnej")]
    public List<string> NumeryDzialekEwidencyjnych { get; set; } 

    [GmlAttribute("numerBudynku")]
    public List<string> NumeryBudynkow { get; set; } 

    [GmlAttribute("numerLokalu")]
    public List<string> NumeryLokali { get; set; }

    [GmlAttribute("numerKw")]
    public List<string> NumeryKw { get; set; } 
}
