namespace GUGiK.PZGiK.Gml;

public static class OsobaValidMapper
{
    public static void MapBaseToValid(Osoba model, OsobaValid valid, Type type)
    {
        if (model is null) throw new ArgumentNullException(nameof(model));
        if (valid is null) throw new ArgumentNullException(nameof(valid));
        if (type is null) throw new ArgumentNullException(nameof(type));

        ValidMapper.MapProperty(
            valid.Imie,
            model.Imie,
            type,
            nameof(Osoba.Imie),
            type.Name + "." + nameof(Osoba.Imie));

        ValidMapper.MapProperty(
            valid.Nazwisko,
            model.Nazwisko,
            type,
            nameof(Osoba.Nazwisko),
            type.Name + "." + nameof(Osoba.Nazwisko));

        ValidMapper.MapProperty(
            valid.Email,
            model.Email,
            type,
            nameof(Osoba.Email),
            type.Name + "." + nameof(Osoba.Email));

        ValidMapper.MapProperty(
            valid.NrTelefonu,
            model.NrTelefonu,
            type,
            nameof(Osoba.NrTelefonu),
            type.Name + "." + nameof(Osoba.NrTelefonu));

        ValidMapper.MapProperty(
            valid.Pesel,
            model.Pesel,
            type,
            nameof(Osoba.Pesel),
            type.Name + "." + nameof(Osoba.Pesel));
    }
    public static void MapBaseToModel(OsobaValid valid, Osoba model)
    {
        if (valid is null) throw new ArgumentNullException(nameof(valid));
        if (model is null) throw new ArgumentNullException(nameof(model));

        model.Imie = valid.Imie.Value;
        model.Nazwisko = valid.Nazwisko.Value;
        model.Email = valid.Email.Value;
        model.NrTelefonu = valid.NrTelefonu.Value;

        model.Pesel = valid.Pesel.Value;
    }
}
