namespace GUGiK.PZGiK.Gml;

[GmlClass("Wniosek")]
public partial class Wniosek
{
    [GmlAttribute("wewnetrznyId")]
    public string? WewnetrznyId { get; set; }

    [GmlAttribute("wniosekEGiB")]
    public WniosekEGiB? WniosekEGiB { get; set; }

    [GmlAttribute("wniosekP")]
    public WniosekP? WniosekP { get; set; }
}
