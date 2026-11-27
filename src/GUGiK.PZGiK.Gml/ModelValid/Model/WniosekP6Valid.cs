namespace GUGiK.PZGiK.Gml;

public sealed class WniosekP6Valid : WniosekP2346Valid
{
    public ListPropertyValid<WniosekP6ZakresMaterialu> ZakresyMaterialow { get; set; } = new();
    public PropertyValid<string?> InneNiewymienione { get; set; } = new();
    public ListPropertyValid<WniosekP6PostacMaterialu> PostacMaterialow { get; set; } = new();
    public PropertyValid<int?> LiczbaEgzemplarzy { get; set; } = new();
}
