namespace GUGiK.PZGiK.Gml;

public static class WniosekValidMapper
{
    public static WniosekValid ToValid(this Wniosek model)
    {
        if (model == null)
        {
            throw new ArgumentNullException(nameof(model));
        }

        var modelPath = nameof(Wniosek);

        WniosekValid valid = new WniosekValid();

        ValidMapper.MapProperty(valid.WewnetrznyId, model.WewnetrznyId, typeof(Wniosek), nameof(Wniosek.WewnetrznyId), $"{modelPath}.{nameof(Wniosek.WewnetrznyId)}");
        ValidMapper.MapProperty(valid.WniosekEGiB, model.WniosekEGiB != null ? model.WniosekEGiB.ToValid() : null, typeof(Wniosek), nameof(Wniosek.WniosekEGiB), $"{modelPath}.{nameof(Wniosek.WniosekEGiB)}");
        ValidMapper.MapProperty(valid.WniosekP, model.WniosekP != null ? model.WniosekP.ToValid() : null, typeof(Wniosek), nameof(Wniosek.WniosekP), $"{modelPath}.{nameof(Wniosek.WniosekP)}");

        return valid;
    }
    public static Wniosek ToModel(this WniosekValid valid)
    {
        if (valid is null) throw new ArgumentNullException(nameof(valid));

        return new Wniosek
        {
            WewnetrznyId = valid.WewnetrznyId.Value,
            WniosekEGiB = valid.WniosekEGiB.Value?.ToModel(),
            WniosekP = valid.WniosekP.Value?.ToModel()
        };
    }
}
