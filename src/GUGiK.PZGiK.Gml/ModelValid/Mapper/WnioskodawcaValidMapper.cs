namespace GUGiK.PZGiK.Gml;

public static class WnioskodawcaValidMapper
{
    public static WnioskodawcaValid ToValid(this Wnioskodawca model)
    {
        if (model == null)
        {
            throw new ArgumentNullException(nameof(model));
        }

        string modelPath = nameof(Wnioskodawca);

        WnioskodawcaValid valid = new WnioskodawcaValid();

        OsobaValidMapper.MapBaseToValid(model, valid, typeof(Wnioskodawca));

        ValidMapper.MapProperty(
            valid.Nazwa,
            model.Nazwa,
            typeof(Wnioskodawca),
            nameof(Wnioskodawca.Nazwa),
            modelPath + "." + nameof(Wnioskodawca.Nazwa));

        ValidMapper.MapProperty(
            valid.Regon,
            model.Regon,
            typeof(Wnioskodawca),
            nameof(Wnioskodawca.Regon),
            modelPath + "." + nameof(Wnioskodawca.Regon));

        ValidMapper.MapProperty(
            valid.RodzajWnioskodawcy,
            model.RodzajWnioskodawcy,
            typeof(Wnioskodawca),
            nameof(Wnioskodawca.RodzajWnioskodawcy),
            modelPath + "." + nameof(Wnioskodawca.RodzajWnioskodawcy));

        ValidMapper.MapProperty(
            valid.Adres,
            model.Adres != null ? model.Adres.ToValid() : null,
            typeof(Wnioskodawca),
            nameof(Wnioskodawca.Adres),
            modelPath + "." + nameof(Wnioskodawca.Adres));

        return valid;
    }
    public static Wnioskodawca ToModel(this WnioskodawcaValid valid)
    {
        if (valid == null)
        {
            throw new ArgumentNullException(nameof(valid));
        }

        Wnioskodawca model = new Wnioskodawca();

        OsobaValidMapper.MapBaseToModel(valid, model);

        model.Nazwa = valid.Nazwa.Value;
        model.Regon = valid.Regon.Value;
        model.RodzajWnioskodawcy = valid.RodzajWnioskodawcy.Value;
        model.Adres = valid.Adres.Value?.ToModel();

        return model;
    }
}
