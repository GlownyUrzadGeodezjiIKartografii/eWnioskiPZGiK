using System;

namespace GUGiK.PZGiK.Gml;

public static class WniosekPValidMapper
{
    public static WniosekPValid ToValid(this WniosekP model)
    {
        if (model == null)
        {
            throw new ArgumentNullException(nameof(model));
        }

        string modelPath = nameof(WniosekP);

        WniosekPValid valid = new WniosekPValid();

        ValidMapper.MapProperty(
            valid.Wnioskodawca,
            model.Wnioskodawca != null ? model.Wnioskodawca.ToValid() : null,
            typeof(WniosekP),
            nameof(WniosekP.Wnioskodawca),
            modelPath + "." + nameof(WniosekP.Wnioskodawca));

        ValidMapper.MapProperty(
            valid.OznaczenieWniosku,
            model.OznaczenieWniosku,
            typeof(WniosekP),
            nameof(WniosekP.OznaczenieWniosku),
            modelPath + "." + nameof(WniosekP.OznaczenieWniosku));

        ValidMapper.MapProperty(
            valid.Data,
            model.Data,
            typeof(WniosekP),
            nameof(WniosekP.Data),
            modelPath + "." + nameof(WniosekP.Data));

        ValidMapper.MapProperty(
            valid.AdresatWniosku,
            model.AdresatWniosku != null ? model.AdresatWniosku.ToValid() : null,
            typeof(WniosekP),
            nameof(WniosekP.AdresatWniosku),
            modelPath + "." + nameof(WniosekP.AdresatWniosku));

        ValidMapper.MapProperty(
            valid.OznaczenieKancelaryjne,
            model.OznaczenieKancelaryjne,
            typeof(WniosekP),
            nameof(WniosekP.OznaczenieKancelaryjne),
            modelPath + "." + nameof(WniosekP.OznaczenieKancelaryjne));

        ValidMapper.MapListProperty(
            valid.OkreslenieMaterialow,
            model.OkreslenieMaterialow,
            typeof(WniosekP),
            nameof(WniosekP.OkreslenieMaterialow),
            modelPath + "." + nameof(WniosekP.OkreslenieMaterialow));

        ValidMapper.MapProperty(
            valid.CelPobraniaMaterialow,
            model.CelPobraniaMaterialow,
            typeof(WniosekP),
            nameof(WniosekP.CelPobraniaMaterialow),
            modelPath + "." + nameof(WniosekP.CelPobraniaMaterialow));

        ValidMapper.MapProperty(
            valid.OsobaWyznaczonaDoKontaktu,
            model.OsobaWyznaczonaDoKontaktu != null ? model.OsobaWyznaczonaDoKontaktu.ToValid() : null,
            typeof(WniosekP),
            nameof(WniosekP.OsobaWyznaczonaDoKontaktu),
            modelPath + "." + nameof(WniosekP.OsobaWyznaczonaDoKontaktu));

        ValidMapper.MapListProperty(
            valid.SposobyUdostepnienia,
            model.SposobyUdostepnienia,
            typeof(WniosekP),
            nameof(WniosekP.SposobyUdostepnienia),
            modelPath + "." + nameof(WniosekP.SposobyUdostepnienia));

        ValidMapper.MapProperty(
            valid.WysylkaNaAdresInny,
            model.WysylkaNaAdresInny != null ? model.WysylkaNaAdresInny.ToValid() : null,
            typeof(WniosekP),
            nameof(WniosekP.WysylkaNaAdresInny),
            modelPath + "." + nameof(WniosekP.WysylkaNaAdresInny));

        ValidMapper.MapProperty(
           valid.EmailDoWysylki,
           model.EmailDoWysylki,
           typeof(WniosekP),
           nameof(WniosekP.EmailDoWysylki),
           modelPath + "." + nameof(WniosekP.EmailDoWysylki));

        ValidMapper.MapProperty(
          valid.InnySposobOdbioru,
          model.InnySposobOdbioru,
          typeof(WniosekP),
          nameof(WniosekP.InnySposobOdbioru),
          modelPath + "." + nameof(WniosekP.InnySposobOdbioru));

        ValidMapper.MapProperty(
           valid.NosnikWnioskodawcyOdbiorOsobisty,
           model.NosnikWnioskodawcyOdbiorOsobisty,
           typeof(WniosekP),
           nameof(WniosekP.NosnikWnioskodawcyOdbiorOsobisty),
           modelPath + "." + nameof(WniosekP.NosnikWnioskodawcyOdbiorOsobisty));

        ValidMapper.MapProperty(
            valid.NosnikWnioskodawcyWskazanyAdres,
            model.NosnikWnioskodawcyWskazanyAdres,
            typeof(WniosekP),
            nameof(WniosekP.NosnikWnioskodawcyWskazanyAdres),
            modelPath + "." + nameof(WniosekP.NosnikWnioskodawcyWskazanyAdres));

        ValidMapper.MapProperty(
            valid.DodatkoweWyjasnienia,
            model.DodatkoweWyjasnienia,
            typeof(WniosekP),
            nameof(WniosekP.DodatkoweWyjasnienia),
            modelPath + "." + nameof(WniosekP.DodatkoweWyjasnienia));


        ValidMapper.MapListProperty(
            valid.WnioskiP1,
            model.WnioskiP1,
            (x, path) => x.ToValid(path),
            typeof(WniosekP),
            nameof(WniosekP.WnioskiP1),
            modelPath + "." + nameof(WniosekP.WnioskiP1));

        ValidMapper.MapListProperty(
            valid.WnioskiP2,
            model.WnioskiP2,
            (x, path) => x.ToValid(path),
            typeof(WniosekP),
            nameof(WniosekP.WnioskiP2),
            modelPath + "." + nameof(WniosekP.WnioskiP2));

        ValidMapper.MapListProperty(
            valid.WnioskiP3,
            model.WnioskiP3,
            (x, path) => x.ToValid(path),
            typeof(WniosekP),
            nameof(WniosekP.WnioskiP3),
            modelPath + "." + nameof(WniosekP.WnioskiP3));

        ValidMapper.MapListProperty(
            valid.WnioskiP4,
            model.WnioskiP4,
            (x, path) => x.ToValid(path),
            typeof(WniosekP),
            nameof(WniosekP.WnioskiP4),
            modelPath + "." + nameof(WniosekP.WnioskiP4));

        ValidMapper.MapListProperty(
            valid.WnioskiP5,
            model.WnioskiP5,
            (x, path) => x.ToValid(path),
            typeof(WniosekP),
            nameof(WniosekP.WnioskiP5),
            modelPath + "." + nameof(WniosekP.WnioskiP5));

        ValidMapper.MapListProperty(
            valid.WnioskiP6,
            model.WnioskiP6,
            (x, path) => x.ToValid(path),
            typeof(WniosekP),
            nameof(WniosekP.WnioskiP6),
            modelPath + "." + nameof(WniosekP.WnioskiP6));

        return valid;
    }
    public static WniosekP ToModel(this WniosekPValid valid)
    {
        if (valid == null)
        {
            throw new ArgumentNullException(nameof(valid));
        }

        WniosekP model = new WniosekP
        {
            Wnioskodawca = valid.Wnioskodawca.Value != null ? valid.Wnioskodawca.Value.ToModel() : null,
            OznaczenieWniosku = valid.OznaczenieWniosku.Value,
            Data = valid.Data.Value,
            AdresatWniosku = valid.AdresatWniosku.Value != null ? valid.AdresatWniosku.Value.ToModel() : null,
            OznaczenieKancelaryjne = valid.OznaczenieKancelaryjne.Value
        };

        model.OkreslenieMaterialow.AddRange(valid.OkreslenieMaterialow.ToList());

        model.CelPobraniaMaterialow = valid.CelPobraniaMaterialow.Value;
        model.OsobaWyznaczonaDoKontaktu = valid.OsobaWyznaczonaDoKontaktu.Value?.ToModel();
        model.SposobyUdostepnienia.AddRange(valid.SposobyUdostepnienia.ToList());
        model.WysylkaNaAdresInny = valid.WysylkaNaAdresInny.Value != null ? valid.WysylkaNaAdresInny.Value.ToModel() : null;
        model.EmailDoWysylki = valid.EmailDoWysylki.Value;
        model.InnySposobOdbioru = valid.InnySposobOdbioru.Value;
        model.NosnikWnioskodawcyOdbiorOsobisty = valid.NosnikWnioskodawcyOdbiorOsobisty.Value;
        model.NosnikWnioskodawcyWskazanyAdres = valid.NosnikWnioskodawcyWskazanyAdres.Value;
        model.DodatkoweWyjasnienia = valid.DodatkoweWyjasnienia.Value;

        model.WnioskiP1.AddRange(valid.WnioskiP1.ToList(x => x.ToModel()));
        model.WnioskiP2.AddRange(valid.WnioskiP2.ToList(x => x.ToModel()));
        model.WnioskiP3.AddRange(valid.WnioskiP3.ToList(x => x.ToModel()));
        model.WnioskiP4.AddRange(valid.WnioskiP4.ToList(x => x.ToModel()));
        model.WnioskiP5.AddRange(valid.WnioskiP5.ToList(x => x.ToModel()));
        model.WnioskiP6.AddRange(valid.WnioskiP6.ToList(x => x.ToModel()));

        return model;
    }
}
