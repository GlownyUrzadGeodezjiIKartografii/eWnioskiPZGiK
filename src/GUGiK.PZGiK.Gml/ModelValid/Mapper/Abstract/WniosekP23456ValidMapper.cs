namespace GUGiK.PZGiK.Gml;

public static class WniosekP23456ValidMapper
{
    public static void MapBaseToValid(WniosekP2346 model, WniosekP2346Valid valid)
    {
        if (model is null) throw new ArgumentNullException(nameof(model));
        if (valid is null) throw new ArgumentNullException(nameof(valid));

        valid.DaneIdentyfikujaceObszar = new PropertyValid<WniosekP2346DaneIdentyfikujaceObszarValid>
        {
            Value = model.DaneIdentyfikujaceObszar is null ? null : model.DaneIdentyfikujaceObszar.ToValid(),
            Validation = new MessageCodeValidation()
            {
                ModelPath = nameof(model.DaneIdentyfikujaceObszar),
            }
        };

        valid.DodatkoweWyjasnienia = new PropertyValid<string?>
        {
            Value = model.DodatkoweWyjasnienia
        };
    }

    public static void MapBaseToModel(WniosekP2346Valid valid, WniosekP2346 model)
    {
        if (valid is null) throw new ArgumentNullException(nameof(valid));
        if (model is null) throw new ArgumentNullException(nameof(model));

        model.DaneIdentyfikujaceObszar = valid.DaneIdentyfikujaceObszar.Value?.ToModel();
        model.DodatkoweWyjasnienia = valid.DodatkoweWyjasnienia.Value;
    }
}
