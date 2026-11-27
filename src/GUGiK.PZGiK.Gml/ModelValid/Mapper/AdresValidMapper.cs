using System;

namespace GUGiK.PZGiK.Gml;

public static class AdresValidMapper
{
    public static AdresValid ToValid(this Adres model)
    {
        if (model == null)
        {
            throw new ArgumentNullException(nameof(model));
        }

        string modelPath = nameof(Adres);

        AdresValid valid = new AdresValid();

        ValidMapper.MapProperty(
            valid.Miejscowosc,
            model.Miejscowosc,
            typeof(Adres),
            nameof(Adres.Miejscowosc),
            modelPath + "." + nameof(Adres.Miejscowosc));

        ValidMapper.MapProperty(
            valid.KodPocztowy,
            model.KodPocztowy,
            typeof(Adres),
            nameof(Adres.KodPocztowy),
            modelPath + "." + nameof(Adres.KodPocztowy));

        ValidMapper.MapProperty(
            valid.Ulica,
            model.Ulica,
            typeof(Adres),
            nameof(Adres.Ulica),
            modelPath + "." + nameof(Adres.Ulica));

        ValidMapper.MapProperty(
            valid.NumerBudynku,
            model.NumerBudynku,
            typeof(Adres),
            nameof(Adres.NumerBudynku),
            modelPath + "." + nameof(Adres.NumerBudynku));

        ValidMapper.MapProperty(
            valid.NumerLokalu,
            model.NumerLokalu,
            typeof(Adres),
            nameof(Adres.NumerLokalu),
            modelPath + "." + nameof(Adres.NumerLokalu));

        ValidMapper.MapProperty(
            valid.EDoreczenie,
            model.EDoreczenie,
            typeof(Adres),
            nameof(Adres.EDoreczenie),
            modelPath + "." + nameof(Adres.EDoreczenie));

        return valid;
    }
    public static Adres ToModel(this AdresValid valid)
    {
        if (valid == null)
        {
            throw new ArgumentNullException(nameof(valid));
        }

        Adres model = new Adres();

        model.Miejscowosc = valid.Miejscowosc.Value;
        model.KodPocztowy = valid.KodPocztowy.Value;
        model.Ulica = valid.Ulica.Value;
        model.NumerBudynku = valid.NumerBudynku.Value;
        model.NumerLokalu = valid.NumerLokalu.Value;
        model.EDoreczenie = valid.EDoreczenie.Value;

        return model;
    }
}
