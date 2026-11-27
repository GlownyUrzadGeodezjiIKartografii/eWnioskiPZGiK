namespace GUGiK.PZGiK.Gml;

public static class WniosekP1DaneIdentyfikujaceObszarValidMapper
{
    public static WniosekP1DaneIdentyfikujaceObszarValid ToValid(this WniosekP1DaneIdentyfikujaceObszar model)
    {
        if (model is null) throw new ArgumentNullException(nameof(model));

        var valid = new WniosekP1DaneIdentyfikujaceObszarValid
        {
            RodzajDanychIdentyfikujacychObszar = new PropertyValid<WniosekP1RodzajDanychIdentyfikujacychObszar?> { Value = model.RodzajDanychIdentyfikujacychObszar },
            GodloArkuszaMapy = new PropertyValid<string> { Value = model.GodloArkuszaMapy },
        };

        DaneIdentyfikujaceObszarValidMapper.MapBaseToValid(model, valid);

        return valid;
    }
    public static WniosekP1DaneIdentyfikujaceObszar ToModel(this WniosekP1DaneIdentyfikujaceObszarValid valid)
    {
        if (valid is null) throw new ArgumentNullException(nameof(valid));

        var model = new WniosekP1DaneIdentyfikujaceObszar
        {
            RodzajDanychIdentyfikujacychObszar = valid.RodzajDanychIdentyfikujacychObszar.Value,
            GodloArkuszaMapy = valid.GodloArkuszaMapy.Value
        };

        DaneIdentyfikujaceObszarValidMapper.MapBaseToModel(valid, model);

        return model;
    }
}
