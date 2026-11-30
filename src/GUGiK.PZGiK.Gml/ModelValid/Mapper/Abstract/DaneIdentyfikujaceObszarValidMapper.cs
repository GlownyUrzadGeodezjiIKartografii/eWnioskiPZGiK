using NetTopologySuite.Geometries;

namespace GUGiK.PZGiK.Gml;

public static class DaneIdentyfikujaceObszarValidMapper
{
    private static ListPropertyValid<string> ToListField(List<string> list)
    {
        var result = new ListPropertyValid<string>();
        if (list is null) return result;

        foreach (var item in list)
            result.Value.Add(new PropertyValid<string> { Value = item });

        return result;
    }
    private static List<string> ToValueList(ListPropertyValid<string> listField)
    {
        var result = new List<string>();
        if (listField?.Value is null) return result;

        foreach (var fv in listField.Value)
        {
            var v = fv?.Value;
            if (!string.IsNullOrWhiteSpace(v))
                result.Add(v);
        }

        return result;
    }

    public static void MapBaseToValid(DaneIdentyfikujaceObszar model, DaneIdentyfikujaceObszarValid valid)
    {
        if (model is null) throw new ArgumentNullException(nameof(model));
        if (valid is null) throw new ArgumentNullException(nameof(valid));

        valid.JednostkiPodzialuTerytKraju = ToListField(model.JednostkiPodzialuTerytKraju);
        valid.JednostkiPodzialuDlaCelowEGiB = ToListField(model.JednostkiPodzialuDlaCelowEGiB);

        valid.WspolrzedneWielokataWUkl2000 = new PropertyValid<MultiPolygon?> { Value = model.WspolrzedneWielokataWUkl2000 };
        valid.WspolrzedneWielokataWUklInnym = new PropertyValid<MultiPolygon?> { Value = model.WspolrzedneWielokataWUklInnym };
        valid.WspolrzedneWielokataWUklInnymLiczbaZalacznikow = new PropertyValid<int?> { Value = model.WspolrzedneWielokataWUklInnymLiczbaZalacznikow };
        valid.WspolrzedneWielokataWUklInnymOpis = new PropertyValid<string?> { Value = model.WspolrzedneWielokataWUklInnymOpis };

        valid.LiczbaZalacznikowGraficznych = new PropertyValid<int?> { Value = model.LiczbaZalacznikowGraficznych };

        valid.ObszarOkreslonyWektorowoWUkl2000 = new PropertyValid<MultiPolygon?> { Value = model.ObszarOkreslonyWektorowoWUkl2000 };
        valid.ObszarOkreslonyWektorowoWUklInnym = new PropertyValid<MultiPolygon?> { Value = model.ObszarOkreslonyWektorowoWUklInnym };
        valid.ObszarOkreslonyWektorowoWUklInnymLiczbaZalacznikow = new PropertyValid<int?> { Value = model.ObszarOkreslonyWektorowoWUklInnymLiczbaZalacznikow };
        valid.ObszarOkreslonyWektorowoWUklInnymOpis = new PropertyValid<string?> { Value = model.ObszarOkreslonyWektorowoWUklInnymOpis };
    }
    public static void MapBaseToModel(DaneIdentyfikujaceObszarValid valid, DaneIdentyfikujaceObszar model)
    {
        if (valid is null) throw new ArgumentNullException(nameof(valid));
        if (model is null) throw new ArgumentNullException(nameof(model));

        model.JednostkiPodzialuTerytKraju.Clear();
        model.JednostkiPodzialuTerytKraju.AddRange(ToValueList(valid.JednostkiPodzialuTerytKraju));

        model.JednostkiPodzialuDlaCelowEGiB.Clear();
        model.JednostkiPodzialuDlaCelowEGiB.AddRange(ToValueList(valid.JednostkiPodzialuDlaCelowEGiB));

        model.WspolrzedneWielokataWUkl2000 = valid.WspolrzedneWielokataWUkl2000.Value;
        model.WspolrzedneWielokataWUklInnym = valid.WspolrzedneWielokataWUklInnym.Value;
        model.WspolrzedneWielokataWUklInnymLiczbaZalacznikow = valid.WspolrzedneWielokataWUklInnymLiczbaZalacznikow.Value;
        model.WspolrzedneWielokataWUklInnymOpis = valid.WspolrzedneWielokataWUklInnymOpis.Value;

        model.LiczbaZalacznikowGraficznych = valid.LiczbaZalacznikowGraficznych.Value;

        model.ObszarOkreslonyWektorowoWUkl2000 = valid.ObszarOkreslonyWektorowoWUkl2000.Value;
        model.ObszarOkreslonyWektorowoWUklInnym = valid.ObszarOkreslonyWektorowoWUklInnym.Value;
        model.ObszarOkreslonyWektorowoWUklInnymLiczbaZalacznikow = valid.ObszarOkreslonyWektorowoWUklInnymLiczbaZalacznikow.Value;
        model.ObszarOkreslonyWektorowoWUklInnymOpis = valid.ObszarOkreslonyWektorowoWUklInnymOpis.Value;
    }
}
