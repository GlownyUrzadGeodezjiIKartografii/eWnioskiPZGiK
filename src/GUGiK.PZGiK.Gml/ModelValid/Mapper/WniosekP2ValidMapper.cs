using System;

namespace GUGiK.PZGiK.Gml;

public static class WniosekP2ValidMapper
{
    public static WniosekP2Valid ToValid(this WniosekP2 model)
    {
        ArgumentNullException.ThrowIfNull(model);

        return model.ToValid(nameof(WniosekP2));
    }
    public static WniosekP2Valid ToValid(this WniosekP2 model, string modelPath)
    {
        ArgumentNullException.ThrowIfNull(model);

        WniosekP2Valid valid = new WniosekP2Valid();

        WniosekP23456ValidMapper.MapBaseToValid(model, valid);

        ValidMapper.MapProperty(
            valid.ZbiorDanych,
            model.ZbiorDanych,
            typeof(WniosekP2),
            nameof(WniosekP2.ZbiorDanych),
            modelPath + "." + nameof(WniosekP2.ZbiorDanych));

        ValidMapper.MapListProperty(
            valid.WybraneObiekty,
            model.WybraneObiekty,
            typeof(WniosekP2),
            nameof(WniosekP2.WybraneObiekty),
            modelPath + "." + nameof(WniosekP2.WybraneObiekty));

        ValidMapper.MapProperty(
            valid.ZakresDzialkiEwidencyjne,
            model.ZakresDzialkiEwidencyjne,
            typeof(WniosekP2),
            nameof(WniosekP2.ZakresDzialkiEwidencyjne),
            modelPath + "." + nameof(WniosekP2.ZakresDzialkiEwidencyjne));

        ValidMapper.MapProperty(
            valid.ZakresBudynki,
            model.ZakresBudynki,
            typeof(WniosekP2),
            nameof(WniosekP2.ZakresBudynki),
            modelPath + "." + nameof(WniosekP2.ZakresBudynki));

        ValidMapper.MapProperty(
          valid.WnioskodawcaInteres,
          model.WnioskodawcaInteres,
          typeof(WniosekP2),
          nameof(WniosekP2.WnioskodawcaInteres),
          modelPath + "." + nameof(WniosekP2.WnioskodawcaInteres));

        ValidMapper.MapProperty(
          valid.InteresPrawnyWynikajacyZ,
          model.InteresPrawnyWynikajacyZ,
          typeof(WniosekP2),
          nameof(WniosekP2.InteresPrawnyWynikajacyZ),
          modelPath + "." + nameof(WniosekP2.InteresPrawnyWynikajacyZ));

        ValidMapper.MapProperty(
            valid.InteresPrawnyWZwiazkuZ,
            model.InteresPrawnyWZwiazkuZ,
            typeof(WniosekP2),
            nameof(WniosekP2.InteresPrawnyWZwiazkuZ),
            modelPath + "." + nameof(WniosekP2.InteresPrawnyWZwiazkuZ));

        return valid;
    }
    public static WniosekP2 ToModel(this WniosekP2Valid valid)
    {
        if (valid == null)
        {
            throw new ArgumentNullException(nameof(valid));
        }

        WniosekP2 model = new WniosekP2();

        WniosekP23456ValidMapper.MapBaseToModel(valid, model);

        model.ZbiorDanych = valid.ZbiorDanych.Value;
        model.ZakresDzialkiEwidencyjne = valid.ZakresDzialkiEwidencyjne.Value;
        model.ZakresBudynki = valid.ZakresBudynki.Value;
        model.WnioskodawcaInteres = valid.WnioskodawcaInteres.Value;
        model.InteresPrawnyWynikajacyZ = valid.InteresPrawnyWynikajacyZ.Value;
        model.InteresPrawnyWZwiazkuZ = valid.InteresPrawnyWZwiazkuZ.Value;

        model.WybraneObiekty.AddRange(valid.WybraneObiekty.ToList());

        return model;
    }
}
