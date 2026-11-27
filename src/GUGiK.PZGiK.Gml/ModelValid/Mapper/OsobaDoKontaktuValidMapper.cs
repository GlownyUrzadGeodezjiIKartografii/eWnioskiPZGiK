using System;

namespace GUGiK.PZGiK.Gml;

public static class OsobaDoKontaktuValidMapper
{
    public static OsobaDoKontaktuValid ToValid(this OsobaDoKontaktu model)
    {
        if (model == null)
        {
            throw new ArgumentNullException(nameof(model));
        }

        string modelPath = nameof(OsobaDoKontaktu);

        OsobaDoKontaktuValid valid = new OsobaDoKontaktuValid();

        ValidMapper.MapProperty(
            valid.Imie,
            model.Imie,
            typeof(OsobaDoKontaktu),
            nameof(OsobaDoKontaktu.Imie),
            modelPath + "." + nameof(OsobaDoKontaktu.Imie));

        ValidMapper.MapProperty(
            valid.Nazwisko,
            model.Nazwisko,
            typeof(OsobaDoKontaktu),
            nameof(OsobaDoKontaktu.Nazwisko),
            modelPath + "." + nameof(OsobaDoKontaktu.Nazwisko));

        ValidMapper.MapProperty(
            valid.Email,
            model.Email,
            typeof(OsobaDoKontaktu),
            nameof(OsobaDoKontaktu.Email),
            modelPath + "." + nameof(OsobaDoKontaktu.Email));

        ValidMapper.MapProperty(
            valid.NrTelefonu,
            model.NrTelefonu,
            typeof(OsobaDoKontaktu),
            nameof(OsobaDoKontaktu.NrTelefonu),
            modelPath + "." + nameof(OsobaDoKontaktu.NrTelefonu));

        return valid;
    }
    public static OsobaDoKontaktu ToModel(this OsobaDoKontaktuValid valid)
    {
        if (valid == null)
        {
            throw new ArgumentNullException(nameof(valid));
        }

        OsobaDoKontaktu model = new OsobaDoKontaktu();

        model.Imie = valid.Imie.Value;
        model.Nazwisko = valid.Nazwisko.Value;
        model.Email = valid.Email.Value;
        model.NrTelefonu = valid.NrTelefonu.Value;

        return model;
    }
}
