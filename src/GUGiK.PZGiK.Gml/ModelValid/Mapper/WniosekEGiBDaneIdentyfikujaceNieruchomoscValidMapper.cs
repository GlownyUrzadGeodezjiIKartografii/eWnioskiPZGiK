using System;
using System.Collections.Generic;
using System.Reflection;

namespace GUGiK.PZGiK.Gml;

public static class WniosekEGiBDaneIdentyfikujaceNieruchomoscValidMapper
{
    public static WniosekEGiBDaneIdentyfikujaceNieruchomoscValid ToValid(this WniosekEGiBDaneIdentyfikujaceNieruchomosc model)
    {
        if (model == null)
        {
            throw new ArgumentNullException(nameof(model));
        }

        string modelPath = nameof(WniosekEGiBDaneIdentyfikujaceNieruchomosc);

        WniosekEGiBDaneIdentyfikujaceNieruchomoscValid valid = new WniosekEGiBDaneIdentyfikujaceNieruchomoscValid();

        ValidMapper.MapProperty(
            valid.Powiat,
            model.Powiat,
            typeof(WniosekEGiBDaneIdentyfikujaceNieruchomosc),
            nameof(WniosekEGiBDaneIdentyfikujaceNieruchomosc.Powiat),
            modelPath + "." + nameof(WniosekEGiBDaneIdentyfikujaceNieruchomosc.Powiat));

        ValidMapper.MapProperty(
            valid.Gmina,
            model.Gmina,
            typeof(WniosekEGiBDaneIdentyfikujaceNieruchomosc),
            nameof(WniosekEGiBDaneIdentyfikujaceNieruchomosc.Gmina),
            modelPath + "." + nameof(WniosekEGiBDaneIdentyfikujaceNieruchomosc.Gmina));

        ValidMapper.MapProperty(
            valid.Obreb,
            model.Obreb,
            typeof(WniosekEGiBDaneIdentyfikujaceNieruchomosc),
            nameof(WniosekEGiBDaneIdentyfikujaceNieruchomosc.Obreb),
            modelPath + "." + nameof(WniosekEGiBDaneIdentyfikujaceNieruchomosc.Obreb));

        ValidMapper.MapProperty(
            valid.Adres,
            model.Adres != null ? model.Adres.ToValid() : null,
            typeof(WniosekEGiBDaneIdentyfikujaceNieruchomosc),
            nameof(WniosekEGiBDaneIdentyfikujaceNieruchomosc.Adres),
            modelPath + "." + nameof(WniosekEGiBDaneIdentyfikujaceNieruchomosc.Adres));

        ValidMapper.MapProperty(
            valid.NrJednostkiRejestrowej,
            model.NrJednostkiRejestrowej,
            typeof(WniosekEGiBDaneIdentyfikujaceNieruchomosc),
            nameof(WniosekEGiBDaneIdentyfikujaceNieruchomosc.NrJednostkiRejestrowej),
            modelPath + "." + nameof(WniosekEGiBDaneIdentyfikujaceNieruchomosc.NrJednostkiRejestrowej));

        valid.NumeryDzialekEwidencyjnych = ToListField(
            model.NumeryDzialekEwidencyjnych,
            typeof(WniosekEGiBDaneIdentyfikujaceNieruchomosc),
            nameof(WniosekEGiBDaneIdentyfikujaceNieruchomosc.NumeryDzialekEwidencyjnych),
            modelPath + "." + nameof(WniosekEGiBDaneIdentyfikujaceNieruchomosc.NumeryDzialekEwidencyjnych));

        valid.NumeryBudynkow = ToListField(
            model.NumeryBudynkow,
            typeof(WniosekEGiBDaneIdentyfikujaceNieruchomosc),
            nameof(WniosekEGiBDaneIdentyfikujaceNieruchomosc.NumeryBudynkow),
            modelPath + "." + nameof(WniosekEGiBDaneIdentyfikujaceNieruchomosc.NumeryBudynkow));

        valid.NumeryLokali = ToListField(
            model.NumeryLokali,
            typeof(WniosekEGiBDaneIdentyfikujaceNieruchomosc),
            nameof(WniosekEGiBDaneIdentyfikujaceNieruchomosc.NumeryLokali),
            modelPath + "." + nameof(WniosekEGiBDaneIdentyfikujaceNieruchomosc.NumeryLokali));

        valid.NumeryKw = ToListField(
            model.NumeryKw,
            typeof(WniosekEGiBDaneIdentyfikujaceNieruchomosc),
            nameof(WniosekEGiBDaneIdentyfikujaceNieruchomosc.NumeryKw),
            modelPath + "." + nameof(WniosekEGiBDaneIdentyfikujaceNieruchomosc.NumeryKw));

        return valid;
    }
    public static WniosekEGiBDaneIdentyfikujaceNieruchomosc ToModel(this WniosekEGiBDaneIdentyfikujaceNieruchomoscValid valid)
    {
        if (valid == null)
        {
            throw new ArgumentNullException(nameof(valid));
        }

        WniosekEGiBDaneIdentyfikujaceNieruchomosc model = new WniosekEGiBDaneIdentyfikujaceNieruchomosc();

        model.Powiat = valid.Powiat.Value;
        model.Gmina = valid.Gmina.Value;
        model.Obreb = valid.Obreb.Value;
        model.Adres = valid.Adres.Value != null ? valid.Adres.Value.ToModel() : null;

        model.NrJednostkiRejestrowej = valid.NrJednostkiRejestrowej.Value;

        model.NumeryDzialekEwidencyjnych.Clear();
        model.NumeryDzialekEwidencyjnych.AddRange(ToValueList(valid.NumeryDzialekEwidencyjnych));

        model.NumeryBudynkow.Clear();
        model.NumeryBudynkow.AddRange(ToValueList(valid.NumeryBudynkow));

        model.NumeryLokali.Clear();
        model.NumeryLokali.AddRange(ToValueList(valid.NumeryLokali));

        model.NumeryKw.Clear();
        model.NumeryKw.AddRange(ToValueList(valid.NumeryKw));

        return model;
    }
    private static ListPropertyValid<string?> ToListField(List<string> list, Type modelType, string modelPropertyName, string modelPath)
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

        ListPropertyValid<string?> result = new ListPropertyValid<string?>();

        for (int i = 0; i < list.Count; i++)
        {
            PropertyValid<string?> fv = new PropertyValid<string?>();
            fv.Value = list[i];
            fv.Validation.ModelPath = modelPath + "[" + i + "]";
            fv.Validation.GmlAttribute = gmlName;
            result.Value.Add(fv);
        }

        return result;
    }
    private static List<string> ToValueList(ListPropertyValid<string?> listField)
    {
        if (listField == null)
        {
            throw new ArgumentNullException(nameof(listField));
        }

        List<string> result = new List<string>();

        for (int i = 0; i < listField.Value.Count; i++)
        {
            PropertyValid<string?> fv = listField.Value[i];
            string? v = fv.Value;

            if (!string.IsNullOrWhiteSpace(v))
            {
                result.Add(v);
            }
        }

        return result;
    }
}
