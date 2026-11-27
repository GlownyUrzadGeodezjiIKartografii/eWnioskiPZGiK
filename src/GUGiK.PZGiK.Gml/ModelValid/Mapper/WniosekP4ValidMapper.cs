using System;

namespace GUGiK.PZGiK.Gml;

public static class WniosekP4ValidMapper
{
    public static WniosekP4Valid ToValid(this WniosekP4 model)
    {
        ArgumentNullException.ThrowIfNull(model);

        return model.ToValid(nameof(WniosekP4));
    }
    public static WniosekP4Valid ToValid(this WniosekP4 model, string modelPath)
    {
        ArgumentNullException.ThrowIfNull(model);

        WniosekP4Valid valid = new WniosekP4Valid();

        WniosekP23456ValidMapper.MapBaseToValid(model, valid);

        ValidMapper.MapProperty(
            valid.ZakresBazy,
            model.ZakresBazy,
            typeof(WniosekP4),
            nameof(WniosekP4.ZakresBazy),
            modelPath + "." + nameof(WniosekP4.ZakresBazy));

        ValidMapper.MapListProperty(
            valid.WybraneZbiory,
            model.WybraneZbiory,
            typeof(WniosekP4),
            nameof(WniosekP4.WybraneZbiory),
            modelPath + "." + nameof(WniosekP4.WybraneZbiory));

        return valid;
    }
    public static WniosekP4 ToModel(this WniosekP4Valid valid)
    {
        if (valid == null)
        {
            throw new ArgumentNullException(nameof(valid));
        }

        WniosekP4 model = new WniosekP4();

        WniosekP23456ValidMapper.MapBaseToModel(valid, model);

        model.ZakresBazy = valid.ZakresBazy.Value;
        model.WybraneZbiory.AddRange(valid.WybraneZbiory.ToList());

        return model;
    }
}
