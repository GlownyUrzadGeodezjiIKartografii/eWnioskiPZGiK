using System;

namespace GUGiK.PZGiK.Gml;

public static class WniosekP5DaneIdentyfikujaceObszarValidMapper
{
    public static WniosekP5DaneIdentyfikujaceObszarValid ToValid(this WniosekP5DaneIdentyfikujaceObszar model)
    {
        if (model == null)
        {
            throw new ArgumentNullException(nameof(model));
        }

        string modelPath = nameof(WniosekP5DaneIdentyfikujaceObszar);

        WniosekP5DaneIdentyfikujaceObszarValid valid = new WniosekP5DaneIdentyfikujaceObszarValid();

        ValidMapper.MapProperty(
            valid.RodzajDanychIdentyfikujacychObszar,
            model.RodzajDanychIdentyfikujacychObszar,
            typeof(WniosekP5DaneIdentyfikujaceObszar),
            nameof(WniosekP5DaneIdentyfikujaceObszar.RodzajDanychIdentyfikujacychObszar),
            modelPath + "." + nameof(WniosekP5DaneIdentyfikujaceObszar.RodzajDanychIdentyfikujacychObszar));

        ValidMapper.MapListProperty(
            valid.JednostkiPodzialuTerytKraju,
            model.JednostkiPodzialuTerytKraju,
            typeof(WniosekP5DaneIdentyfikujaceObszar),
            nameof(WniosekP5DaneIdentyfikujaceObszar.JednostkiPodzialuTerytKraju),
            modelPath + "." + nameof(WniosekP5DaneIdentyfikujaceObszar.JednostkiPodzialuTerytKraju));

        ValidMapper.MapListProperty(
            valid.JednostkiPodzialuDlaCelowEGiB,
            model.JednostkiPodzialuDlaCelowEGiB,
            typeof(WniosekP5DaneIdentyfikujaceObszar),
            nameof(WniosekP5DaneIdentyfikujaceObszar.JednostkiPodzialuDlaCelowEGiB),
            modelPath + "." + nameof(WniosekP5DaneIdentyfikujaceObszar.JednostkiPodzialuDlaCelowEGiB));

        ValidMapper.MapProperty(
            valid.DodatkoweWyjasnienia,
            model.DodatkoweWyjasnienia,
            typeof(WniosekP5DaneIdentyfikujaceObszar),
            nameof(WniosekP5DaneIdentyfikujaceObszar.DodatkoweWyjasnienia),
            modelPath + "." + nameof(WniosekP5DaneIdentyfikujaceObszar.DodatkoweWyjasnienia));

        return valid;
    }
    public static WniosekP5DaneIdentyfikujaceObszar ToModel(this WniosekP5DaneIdentyfikujaceObszarValid valid)
    {
        if (valid == null)
        {
            throw new ArgumentNullException(nameof(valid));
        }

        WniosekP5DaneIdentyfikujaceObszar model = new WniosekP5DaneIdentyfikujaceObszar();

        model.RodzajDanychIdentyfikujacychObszar = valid.RodzajDanychIdentyfikujacychObszar.Value;
        model.DodatkoweWyjasnienia = valid.DodatkoweWyjasnienia.Value;

        model.JednostkiPodzialuTerytKraju.AddRange(valid.JednostkiPodzialuTerytKraju.ToList());
        model.JednostkiPodzialuDlaCelowEGiB.AddRange(valid.JednostkiPodzialuDlaCelowEGiB.ToList());

        return model;
    }
}
