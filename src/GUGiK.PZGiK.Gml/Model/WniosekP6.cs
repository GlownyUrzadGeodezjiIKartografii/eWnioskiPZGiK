namespace GUGiK.PZGiK.Gml;

[GmlClass("WniosekP6")]
public class WniosekP6 : WniosekP2346
{
    public WniosekP6()
    {
        ZakresyMaterialow = [];
        PostacMaterialow = [];
    }


    [GmlAttribute("zakresMaterialu")]
    public List<WniosekP6ZakresMaterialu> ZakresyMaterialow { get; set; }

    [GmlAttribute("inneNiewymienione")]
    public string? InneNiewymienione { get; set; }

    [GmlAttribute("postacMaterialu")]
    public List<WniosekP6PostacMaterialu> PostacMaterialow { get; set; }

    [GmlAttribute("liczbaEgzemplarzy")]
    public int? LiczbaEgzemplarzy { get; set; }
}
