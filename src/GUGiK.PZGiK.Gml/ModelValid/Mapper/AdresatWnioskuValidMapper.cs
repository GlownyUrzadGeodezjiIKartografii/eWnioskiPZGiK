using System;

namespace GUGiK.PZGiK.Gml;

public static class AdresatWnioskuValidMapper
{
    public static AdresatWnioskuValid ToValid(this AdresatWniosku model)
    {
        if (model == null)
        {
            throw new ArgumentNullException(nameof(model));
        }

        string modelPath = nameof(AdresatWniosku);

        AdresatWnioskuValid valid = new AdresatWnioskuValid();

        ValidMapper.MapProperty(
            valid.RodzajAdresata,
            model.RodzajAdresata,
            typeof(AdresatWniosku),
            nameof(AdresatWniosku.RodzajAdresata),
            modelPath + "." + nameof(AdresatWniosku.RodzajAdresata));

        ValidMapper.MapProperty(
            valid.Teryt,
            model.Teryt,
            typeof(AdresatWniosku),
            nameof(AdresatWniosku.Teryt),
            modelPath + "." + nameof(AdresatWniosku.Teryt));

        ValidMapper.MapProperty(
            valid.NazwaOrganu,
            model.NazwaOrganu,
            typeof(AdresatWniosku),
            nameof(AdresatWniosku.NazwaOrganu),
            modelPath + "." + nameof(AdresatWniosku.NazwaOrganu));

        ValidMapper.MapProperty(
            valid.NazwaJednostkiOrganizacyjnej,
            model.NazwaJednostkiOrganizacyjnej,
            typeof(AdresatWniosku),
            nameof(AdresatWniosku.NazwaJednostkiOrganizacyjnej),
            modelPath + "." + nameof(AdresatWniosku.NazwaJednostkiOrganizacyjnej));

        ValidMapper.MapProperty(
            valid.Adres,
            model.Adres != null ? model.Adres.ToValid() : null,
            typeof(AdresatWniosku),
            nameof(AdresatWniosku.Adres),
            modelPath + "." + nameof(AdresatWniosku.Adres));

        return valid;
    }
    public static AdresatWniosku ToModel(this AdresatWnioskuValid valid)
    {
        if (valid == null)
        {
            throw new ArgumentNullException(nameof(valid));
        }

        AdresatWniosku model = new AdresatWniosku();

        model.RodzajAdresata = valid.RodzajAdresata.Value;
        model.Teryt = valid.Teryt.Value;
        model.NazwaOrganu = valid.NazwaOrganu.Value;
        model.NazwaJednostkiOrganizacyjnej = valid.NazwaJednostkiOrganizacyjnej.Value;
        model.Adres = valid.Adres.Value != null ? valid.Adres.Value.ToModel() : null;

        return model;
    }
}
