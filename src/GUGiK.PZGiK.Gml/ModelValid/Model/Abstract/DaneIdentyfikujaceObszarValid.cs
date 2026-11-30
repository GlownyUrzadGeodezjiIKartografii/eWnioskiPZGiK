using NetTopologySuite.Geometries;

namespace GUGiK.PZGiK.Gml;

public abstract class DaneIdentyfikujaceObszarValid : ClassValid
{
    public ListPropertyValid<string> JednostkiPodzialuTerytKraju { get; set; } = new();
    public ListPropertyValid<string> JednostkiPodzialuDlaCelowEGiB { get; set; } = new();

    public PropertyValid<MultiPolygon?> WspolrzedneWielokataWUkl2000 { get; set; } = new();
    public PropertyValid<MultiPolygon?> WspolrzedneWielokataWUklInnym { get; set; } = new();
    public PropertyValid<int?> WspolrzedneWielokataWUklInnymLiczbaZalacznikow { get; set; } = new();
    public PropertyValid<string?> WspolrzedneWielokataWUklInnymOpis { get; set; } = new();

    public PropertyValid<int?> LiczbaZalacznikowGraficznych { get; set; } = new();

    public PropertyValid<MultiPolygon?> ObszarOkreslonyWektorowoWUkl2000 { get; set; } = new();
    public PropertyValid<MultiPolygon?> ObszarOkreslonyWektorowoWUklInnym { get; set; } = new();
    public PropertyValid<int?> ObszarOkreslonyWektorowoWUklInnymLiczbaZalacznikow { get; set; } = new();
    public PropertyValid<string?> ObszarOkreslonyWektorowoWUklInnymOpis { get; set; } = new();
}
