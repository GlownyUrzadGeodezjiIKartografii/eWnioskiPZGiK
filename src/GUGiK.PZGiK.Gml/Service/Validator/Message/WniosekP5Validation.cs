namespace GUGiK.PZGiK.Gml;

public sealed class WniosekP5Validation : IValidation<WniosekP5Valid>
{
    public WniosekP5Validation(WniosekP5Valid valid)
    {
        Valid = valid ?? throw new ArgumentNullException(nameof(valid));
    }

    public WniosekP5Valid Valid { get; }
}
