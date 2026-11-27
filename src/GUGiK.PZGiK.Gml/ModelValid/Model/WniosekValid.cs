namespace GUGiK.PZGiK.Gml;

public sealed class WniosekValid : ClassValid
{
    public PropertyValid<string?> WewnetrznyId { get; set; } = new();

    public PropertyValid<WniosekPValid?> WniosekP { get; set; } = new();
    public PropertyValid<WniosekEGiBValid?> WniosekEGiB { get; set; } = new();
}
