using System;

namespace GUGiK.PZGiK.Gml;

public static class WniosekP6ValidMapper
{
    public static WniosekP6Valid ToValid(this WniosekP6 model)
    {
        ArgumentNullException.ThrowIfNull(model);

        return model.ToValid(nameof(WniosekP6));
    }
    public static WniosekP6Valid ToValid(this WniosekP6 model, string modelPath)
    {
        ArgumentNullException.ThrowIfNull(model);

        WniosekP6Valid valid = new WniosekP6Valid();

        WniosekP23456ValidMapper.MapBaseToValid(model, valid);

        ValidMapper.MapListProperty(
            valid.ZakresyMaterialow,
            model.ZakresyMaterialow,
            typeof(WniosekP6),
            nameof(WniosekP6.ZakresyMaterialow),
            modelPath + "." + nameof(WniosekP6.ZakresyMaterialow));

        ValidMapper.MapProperty(
            valid.InneNiewymienione,
            model.InneNiewymienione,
            typeof(WniosekP6),
            nameof(WniosekP6.InneNiewymienione),
            modelPath + "." + nameof(WniosekP6.InneNiewymienione));

        ValidMapper.MapListProperty(
            valid.PostacMaterialow,
            model.PostacMaterialow,
            typeof(WniosekP6),
            nameof(WniosekP6.PostacMaterialow),
            modelPath + "." + nameof(WniosekP6.PostacMaterialow));

        ValidMapper.MapProperty(
            valid.LiczbaEgzemplarzy,
            model.LiczbaEgzemplarzy,
            typeof(WniosekP6),
            nameof(WniosekP6.LiczbaEgzemplarzy),
            modelPath + "." + nameof(WniosekP6.LiczbaEgzemplarzy));

        return valid;
    }
    public static WniosekP6 ToModel(this WniosekP6Valid valid)
    {
        if (valid == null)
        {
            throw new ArgumentNullException(nameof(valid));
        }

        WniosekP6 model = new WniosekP6();

        WniosekP23456ValidMapper.MapBaseToModel(valid, model);

        model.InneNiewymienione = valid.InneNiewymienione.Value;
        model.LiczbaEgzemplarzy = valid.LiczbaEgzemplarzy.Value;

        model.ZakresyMaterialow.AddRange(valid.ZakresyMaterialow.ToList());
        model.PostacMaterialow.AddRange(valid.PostacMaterialow.ToList());

        return model;
    }
}
