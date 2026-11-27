using System;

namespace GUGiK.PZGiK.Gml;

public static class WniosekP5ValidMapper
{
    public static WniosekP5Valid ToValid(this WniosekP5 model)
    {
        ArgumentNullException.ThrowIfNull(model);

        return model.ToValid(nameof(WniosekP5));
    }
    public static WniosekP5Valid ToValid(this WniosekP5 model, string modelPath)
    {
        ArgumentNullException.ThrowIfNull(model);

        WniosekP5Valid valid = new WniosekP5Valid();

        ValidMapper.MapListProperty(
            valid.KopieRejestrow,
            model.KopieRejestrow,
            typeof(WniosekP5),
            nameof(WniosekP5.KopieRejestrow),
            modelPath + "." + nameof(WniosekP5.KopieRejestrow));

        ValidMapper.MapProperty(
            valid.ZakresRejestru,
            model.ZakresRejestru,
            typeof(WniosekP5),
            nameof(WniosekP5.ZakresRejestru),
            modelPath + "." + nameof(WniosekP5.ZakresRejestru));

        ValidMapper.MapListProperty(
            valid.KopieKartotek,
            model.KopieKartotek,
            typeof(WniosekP5),
            nameof(WniosekP5.KopieKartotek),
            modelPath + "." + nameof(WniosekP5.KopieKartotek));

        ValidMapper.MapListProperty(
            valid.WykazySkorowidze,
            model.WykazySkorowidze,
            typeof(WniosekP5),
            nameof(WniosekP5.WykazySkorowidze),
            modelPath + "." + nameof(WniosekP5.WykazySkorowidze));

        ValidMapper.MapListProperty(
            valid.PostacMaterialow,
            model.PostacMaterialow,
            typeof(WniosekP5),
            nameof(WniosekP5.PostacMaterialow),
            modelPath + "." + nameof(WniosekP5.PostacMaterialow));

        ValidMapper.MapProperty(
          valid.WnioskodawcaInteres,
          model.WnioskodawcaInteres,
          typeof(WniosekP5),
          nameof(WniosekP5.WnioskodawcaInteres),
          modelPath + "." + nameof(WniosekP5.WnioskodawcaInteres));

        ValidMapper.MapProperty(
          valid.InteresPrawnyWynikajacyZ,
          model.InteresPrawnyWynikajacyZ,
          typeof(WniosekP5),
          nameof(WniosekP5.InteresPrawnyWynikajacyZ),
          modelPath + "." + nameof(WniosekP5.InteresPrawnyWynikajacyZ));

        ValidMapper.MapProperty(
            valid.InteresPrawnyWZwiazkuZ,
            model.InteresPrawnyWZwiazkuZ,
            typeof(WniosekP5),
            nameof(WniosekP5.InteresPrawnyWZwiazkuZ),
            modelPath + "." + nameof(WniosekP5.InteresPrawnyWZwiazkuZ));

        ValidMapper.MapProperty<WniosekP5DaneIdentyfikujaceObszarValid>(
            valid.DaneIdentyfikujaceObszar,
            model.DaneIdentyfikujaceObszar == null ? null! : model.DaneIdentyfikujaceObszar.ToValid(),
            typeof(WniosekP5),
            nameof(WniosekP5.DaneIdentyfikujaceObszar),
            modelPath + "." + nameof(WniosekP5.DaneIdentyfikujaceObszar));

        ValidMapper.MapProperty(
            valid.DodatkoweWyjasnienia,
            model.DodatkoweWyjasnienia,
            typeof(WniosekP5),
            nameof(WniosekP5.DodatkoweWyjasnienia),
            modelPath + "." + nameof(WniosekP5.DodatkoweWyjasnienia));

        return valid;
    }
    public static WniosekP5 ToModel(this WniosekP5Valid valid)
    {
        if (valid == null)
        {
            throw new ArgumentNullException(nameof(valid));
        }

        WniosekP5 model = new WniosekP5();

        model.ZakresRejestru = valid.ZakresRejestru.Value;
        model.WnioskodawcaInteres = valid.WnioskodawcaInteres.Value;
        model.InteresPrawnyWynikajacyZ = valid.InteresPrawnyWynikajacyZ.Value;
        model.InteresPrawnyWZwiazkuZ = valid.InteresPrawnyWZwiazkuZ.Value;
        model.DaneIdentyfikujaceObszar = valid.DaneIdentyfikujaceObszar.Value?.ToModel();
        model.DodatkoweWyjasnienia = valid.DodatkoweWyjasnienia.Value;

        model.KopieRejestrow.AddRange(valid.KopieRejestrow.ToList());
        model.KopieKartotek.AddRange(valid.KopieKartotek.ToList());
        model.WykazySkorowidze.AddRange(valid.WykazySkorowidze.ToList());
        model.PostacMaterialow.AddRange(valid.PostacMaterialow.ToList());

        return model;
    }
}
