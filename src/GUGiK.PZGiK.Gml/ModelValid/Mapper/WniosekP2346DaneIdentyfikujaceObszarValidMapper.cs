using System;

namespace GUGiK.PZGiK.Gml;

public static class WniosekP2346DaneIdentyfikujaceObszarValidMapper
{
    public static WniosekP2346DaneIdentyfikujaceObszarValid ToValid(this WniosekP2346DaneIdentyfikujaceObszar model)
    {
        if (model == null)
        {
            throw new ArgumentNullException(nameof(model));
        }

        string modelPath = nameof(WniosekP2346DaneIdentyfikujaceObszar);

        WniosekP2346DaneIdentyfikujaceObszarValid valid = new WniosekP2346DaneIdentyfikujaceObszarValid();

        DaneIdentyfikujaceObszarValidMapper.MapBaseToValid(model, valid);

        ValidMapper.MapProperty(
            valid.RodzajDanychIdentyfikujacychObszar,
            model.RodzajDanychIdentyfikujacychObszar,
            typeof(WniosekP2346DaneIdentyfikujaceObszar),
            nameof(WniosekP2346DaneIdentyfikujaceObszar.RodzajDanychIdentyfikujacychObszar),
            modelPath + "." + nameof(WniosekP2346DaneIdentyfikujaceObszar.RodzajDanychIdentyfikujacychObszar));

        return valid;
    }
    public static WniosekP2346DaneIdentyfikujaceObszar ToModel(this WniosekP2346DaneIdentyfikujaceObszarValid valid)
    {
        if (valid == null)
        {
            throw new ArgumentNullException(nameof(valid));
        }

        WniosekP2346DaneIdentyfikujaceObszar model = new WniosekP2346DaneIdentyfikujaceObszar();

        DaneIdentyfikujaceObszarValidMapper.MapBaseToModel(valid, model);

        model.RodzajDanychIdentyfikujacychObszar = valid.RodzajDanychIdentyfikujacychObszar.Value;

        return model;
    }
}
