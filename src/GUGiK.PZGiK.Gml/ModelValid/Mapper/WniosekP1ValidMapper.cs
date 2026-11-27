using System;

namespace GUGiK.PZGiK.Gml;

public static class WniosekP1ValidMapper
{
    public static WniosekP1Valid ToValid(this WniosekP1 model)
    {
        ArgumentNullException.ThrowIfNull(model);

        return model.ToValid(nameof(WniosekP1));
    }
    public static WniosekP1Valid ToValid(this WniosekP1 model, string modelPath)
    {
        ArgumentNullException.ThrowIfNull(model);

        var valid = new WniosekP1Valid();

        ValidMapper.MapProperty(
            valid.RodzajMapy,
            model.RodzajMapy,
            typeof(WniosekP1),
            nameof(WniosekP1.RodzajMapy),
            modelPath + "." + nameof(WniosekP1.RodzajMapy));

        ValidMapper.MapProperty(
            valid.PostacMapy,
            model.PostacMapy,
            typeof(WniosekP1),
            nameof(WniosekP1.PostacMapy),
            modelPath + "." + nameof(WniosekP1.PostacMapy));

        ValidMapper.MapProperty(
            valid.LiczbaEgzemplarzyMapyDrukowanej,
            model.LiczbaEgzemplarzyMapyDrukowanej,
            typeof(WniosekP1),
            nameof(WniosekP1.LiczbaEgzemplarzyMapyDrukowanej),
            modelPath + "." + nameof(WniosekP1.LiczbaEgzemplarzyMapyDrukowanej));

        ValidMapper.MapProperty(
            valid.SkalaMapy,
            model.SkalaMapy,
            typeof(WniosekP1),
            nameof(WniosekP1.SkalaMapy),
            modelPath + "." + nameof(WniosekP1.SkalaMapy));

        ValidMapper.MapProperty(
            valid.FormatWydrukuMapy,
            model.FormatWydrukuMapy,
            typeof(WniosekP1),
            nameof(WniosekP1.FormatWydrukuMapy),
            modelPath + "." + nameof(WniosekP1.FormatWydrukuMapy));

        ValidMapper.MapProperty(
            valid.KolorystykaWydrukuMapy,
            model.KolorystykaWydrukuMapy,
            typeof(WniosekP1),
            nameof(WniosekP1.KolorystykaWydrukuMapy),
            modelPath + "." + nameof(WniosekP1.KolorystykaWydrukuMapy));

        ValidMapper.MapProperty(
            valid.DaneIdentyfikujaceObszar,
            model.DaneIdentyfikujaceObszar == null ? null! : model.DaneIdentyfikujaceObszar.ToValid(),
            typeof(WniosekP1),
            nameof(WniosekP1.DaneIdentyfikujaceObszar),
            modelPath + "." + nameof(WniosekP1.DaneIdentyfikujaceObszar));

        ValidMapper.MapProperty(
            valid.DodatkoweWyjasnienia,
            model.DodatkoweWyjasnienia,
            typeof(WniosekP1),
            nameof(WniosekP1.DodatkoweWyjasnienia),
            modelPath + "." + nameof(WniosekP1.DodatkoweWyjasnienia));

        return valid;
    }
    public static WniosekP1 ToModel(this WniosekP1Valid valid)
    {
        if (valid == null)
        {
            throw new ArgumentNullException(nameof(valid));
        }

        WniosekP1 model = new WniosekP1
        {
            RodzajMapy = valid.RodzajMapy.Value,
            PostacMapy = valid.PostacMapy.Value,
            LiczbaEgzemplarzyMapyDrukowanej = valid.LiczbaEgzemplarzyMapyDrukowanej.Value,
            SkalaMapy = valid.SkalaMapy.Value,
            FormatWydrukuMapy = valid.FormatWydrukuMapy.Value,
            KolorystykaWydrukuMapy = valid.KolorystykaWydrukuMapy.Value,
            DaneIdentyfikujaceObszar = valid.DaneIdentyfikujaceObszar.Value != null ? valid.DaneIdentyfikujaceObszar.Value.ToModel() : null,
            DodatkoweWyjasnienia = valid.DodatkoweWyjasnienia.Value
        };

        return model;
    }
}
