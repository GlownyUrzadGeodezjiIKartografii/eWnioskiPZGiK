using System;

namespace GUGiK.PZGiK.Gml;

public static class WniosekP3ValidMapper
{
    public static WniosekP3Valid ToValid(this WniosekP3 model)
    {
        ArgumentNullException.ThrowIfNull(model);

        return model.ToValid(nameof(WniosekP3));
    }
    public static WniosekP3Valid ToValid(this WniosekP3 model, string modelPath)
    {
        ArgumentNullException.ThrowIfNull(model);

        WniosekP3Valid valid = new WniosekP3Valid();

        WniosekP23456ValidMapper.MapBaseToValid(model, valid);

        ValidMapper.MapProperty(
            valid.ZakresBazy,
            model.ZakresBazy,
            typeof(WniosekP3),
            nameof(WniosekP3.ZakresBazy),
            modelPath + "." + nameof(WniosekP3.ZakresBazy));

        ValidMapper.MapListProperty(
            valid.WybraneKlasy,
            model.WybraneKlasy,
            typeof(WniosekP3),
            nameof(WniosekP3.WybraneKlasy),
            modelPath + "." + nameof(WniosekP3.WybraneKlasy));

        return valid;
    }
    public static WniosekP3 ToModel(this WniosekP3Valid valid)
    {
        if (valid == null)
        {
            throw new ArgumentNullException(nameof(valid));
        }

        WniosekP3 model = new WniosekP3();

        WniosekP23456ValidMapper.MapBaseToModel(valid, model);

        model.ZakresBazy = valid.ZakresBazy.Value;
        model.WybraneKlasy.AddRange(valid.WybraneKlasy.ToList());

        return model;
    }
}
