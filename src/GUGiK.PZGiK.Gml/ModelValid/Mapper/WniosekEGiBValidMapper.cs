using System;
using System.Collections.Generic;
using System.Reflection;

namespace GUGiK.PZGiK.Gml;

public static class WniosekEGiBValidMapper
{
    public static WniosekEGiBValid ToValid(this WniosekEGiB model)
    {
        if (model == null)
        {
            throw new ArgumentNullException(nameof(model));
        }

        string modelPath = nameof(WniosekEGiB);

        WniosekEGiBValid valid = new WniosekEGiBValid();

        ValidMapper.MapProperty(
            valid.Wnioskodawca,
            model.Wnioskodawca != null ? model.Wnioskodawca.ToValid() : null,
            typeof(WniosekEGiB),
            nameof(WniosekEGiB.Wnioskodawca),
            modelPath + "." + nameof(WniosekEGiB.Wnioskodawca));

        ValidMapper.MapProperty(
            valid.OznaczenieWniosku,
            model.OznaczenieWniosku,
            typeof(WniosekEGiB),
            nameof(WniosekEGiB.OznaczenieWniosku),
            modelPath + "." + nameof(WniosekEGiB.OznaczenieWniosku));

        ValidMapper.MapProperty(
            valid.Data,
            model.Data,
            typeof(WniosekEGiB),
            nameof(WniosekEGiB.Data),
            modelPath + "." + nameof(WniosekEGiB.Data));

        ValidMapper.MapProperty(
            valid.AdresatWniosku,
            model.AdresatWniosku != null ? model.AdresatWniosku.ToValid() : null,
            typeof(WniosekEGiB),
            nameof(WniosekEGiB.AdresatWniosku),
            modelPath + "." + nameof(WniosekEGiB.AdresatWniosku));

        ValidMapper.MapProperty(
            valid.OznaczenieKancelaryjne,
            model.OznaczenieKancelaryjne,
            typeof(WniosekEGiB),
            nameof(WniosekEGiB.OznaczenieKancelaryjne),
            modelPath + "." + nameof(WniosekEGiB.OznaczenieKancelaryjne));

        valid.PrzedmiotyWniosku = ToEnumListField(
            model.PrzedmiotyWniosku,
            typeof(WniosekEGiB),
            nameof(WniosekEGiB.PrzedmiotyWniosku),
            modelPath + "." + nameof(WniosekEGiB.PrzedmiotyWniosku));

        ValidMapper.MapProperty(
            valid.DaneIdentyfikujaceNieruchomosc,
            model.DaneIdentyfikujaceNieruchomosc != null ? model.DaneIdentyfikujaceNieruchomosc.ToValid() : null,
            typeof(WniosekEGiB),
            nameof(WniosekEGiB.DaneIdentyfikujaceNieruchomosc),
            modelPath + "." + nameof(WniosekEGiB.DaneIdentyfikujaceNieruchomosc));

        ValidMapper.MapProperty(
            valid.WnioskodawcaInteres,
            model.WnioskodawcaInteres,
            typeof(WniosekEGiB),
            nameof(WniosekEGiB.WnioskodawcaInteres),
            modelPath + "." + nameof(WniosekEGiB.WnioskodawcaInteres));

        ValidMapper.MapProperty(
            valid.InteresPrawnyWynikajacyZ,
            model.InteresPrawnyWynikajacyZ,
            typeof(WniosekEGiB),
            nameof(WniosekEGiB.InteresPrawnyWynikajacyZ),
            modelPath + "." + nameof(WniosekEGiB.InteresPrawnyWynikajacyZ));

        ValidMapper.MapProperty(
            valid.InteresPrawnyWZwiazkuZ,
            model.InteresPrawnyWZwiazkuZ,
            typeof(WniosekEGiB),
            nameof(WniosekEGiB.InteresPrawnyWZwiazkuZ),
            modelPath + "." + nameof(WniosekEGiB.InteresPrawnyWZwiazkuZ));

        ValidMapper.MapProperty(
            valid.OsobaWyznaczonaDoKontaktu,
            model.OsobaWyznaczonaDoKontaktu != null ? model.OsobaWyznaczonaDoKontaktu.ToValid() : null,
            typeof(WniosekEGiB),
            nameof(WniosekEGiB.OsobaWyznaczonaDoKontaktu),
            modelPath + "." + nameof(WniosekEGiB.OsobaWyznaczonaDoKontaktu));

        valid.PostacDokumentow = ToEnumListField(
            model.PostacDokumentow,
            typeof(WniosekEGiB),
            nameof(WniosekEGiB.PostacDokumentow),
            modelPath + "." + nameof(WniosekEGiB.PostacDokumentow));

        ValidMapper.MapListProperty(
            valid.SposobyOdbioru,
            model.SposobyOdbioru,
            typeof(WniosekEGiB),
            nameof(WniosekEGiB.SposobyOdbioru),
            modelPath + "." + nameof(WniosekEGiB.SposobyOdbioru));

        ValidMapper.MapProperty(
            valid.WysylkaNaAdresInny,
            model.WysylkaNaAdresInny != null ? model.WysylkaNaAdresInny.ToValid() : null,
            typeof(WniosekEGiB),
            nameof(WniosekEGiB.WysylkaNaAdresInny),
            modelPath + "." + nameof(WniosekEGiB.WysylkaNaAdresInny));

        ValidMapper.MapProperty(
            valid.InnySposobOdbioru,
            model.InnySposobOdbioru,
            typeof(WniosekEGiB),
            nameof(WniosekEGiB.InnySposobOdbioru),
            modelPath + "." + nameof(WniosekEGiB.InnySposobOdbioru));

        ValidMapper.MapProperty(
            valid.DodatkoweWyjasnienia,
            model.DodatkoweWyjasnienia,
            typeof(WniosekEGiB),
            nameof(WniosekEGiB.DodatkoweWyjasnienia),
            modelPath + "." + nameof(WniosekEGiB.DodatkoweWyjasnienia));

        return valid;
    }
    public static WniosekEGiB ToModel(this WniosekEGiBValid valid)
    {
        if (valid == null)
        {
            throw new ArgumentNullException(nameof(valid));
        }

        WniosekEGiB model = new WniosekEGiB();

        model.Wnioskodawca = valid.Wnioskodawca.Value != null ? valid.Wnioskodawca.Value.ToModel() : null;
        model.OznaczenieWniosku = valid.OznaczenieWniosku.Value;
        model.Data = valid.Data.Value;
        model.AdresatWniosku = valid.AdresatWniosku.Value != null ? valid.AdresatWniosku.Value.ToModel() : null;
        model.OznaczenieKancelaryjne = valid.OznaczenieKancelaryjne.Value;

        model.DaneIdentyfikujaceNieruchomosc = valid.DaneIdentyfikujaceNieruchomosc.Value != null ? valid.DaneIdentyfikujaceNieruchomosc.Value.ToModel() : null;
        model.WnioskodawcaInteres = valid.WnioskodawcaInteres.Value;
        model.InteresPrawnyWynikajacyZ = valid.InteresPrawnyWynikajacyZ.Value;
        model.InteresPrawnyWZwiazkuZ = valid.InteresPrawnyWZwiazkuZ.Value;
        model.OsobaWyznaczonaDoKontaktu = valid.OsobaWyznaczonaDoKontaktu.Value != null ? valid.OsobaWyznaczonaDoKontaktu.Value.ToModel() : null;

        model.SposobyOdbioru.Clear();
        model.SposobyOdbioru.AddRange(valid.SposobyOdbioru.ToList());

        model.WysylkaNaAdresInny = valid.WysylkaNaAdresInny.Value != null ? valid.WysylkaNaAdresInny.Value.ToModel() : null;
        model.InnySposobOdbioru = valid.InnySposobOdbioru.Value;
        model.DodatkoweWyjasnienia = valid.DodatkoweWyjasnienia.Value;

        model.PrzedmiotyWniosku.Clear();
        model.PrzedmiotyWniosku.AddRange(valid.PrzedmiotyWniosku.ToList());

        model.PostacDokumentow.Clear();
        model.PostacDokumentow.AddRange(valid.PostacDokumentow.ToList());

        return model;
    }
    private static ListPropertyValid<TEnum> ToEnumListField<TEnum>(List<TEnum> list, Type modelType, string modelPropertyName, string modelPath)
    {
        if (list == null)
        {
            throw new ArgumentNullException(nameof(list));
        }

        PropertyInfo? p = modelType.GetProperty(modelPropertyName, BindingFlags.Instance | BindingFlags.Public);

        if (p == null)
        {
            throw new InvalidOperationException("Nie znaleziono właściwości modelu: " + modelType.FullName + "." + modelPropertyName);
        }

        string gmlName = p.GetGmlName();

        ListPropertyValid<TEnum> result = new ListPropertyValid<TEnum>();

        for (int i = 0; i < list.Count; i++)
        {
            PropertyValid<TEnum> fv = new PropertyValid<TEnum>();
            fv.Value = list[i];
            fv.Validation.ModelPath = modelPath + "[" + i + "]";
            fv.Validation.GmlAttribute = gmlName;
            result.Value.Add(fv);
        }

        return result;
    }

}
