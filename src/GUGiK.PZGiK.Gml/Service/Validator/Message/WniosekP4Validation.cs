namespace GUGiK.PZGiK.Gml;

public sealed class WniosekP4Validation : IValidation<WniosekP4Valid>
{
    public WniosekP4Validation(WniosekP4Valid valid)
    {
        Valid = valid ?? throw new ArgumentNullException(nameof(valid));
    }

    public WniosekP4Valid Valid { get; }
}
