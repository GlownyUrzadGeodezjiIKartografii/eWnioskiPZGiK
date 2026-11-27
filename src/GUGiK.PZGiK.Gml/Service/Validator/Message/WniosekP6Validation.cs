namespace GUGiK.PZGiK.Gml;

public sealed class WniosekP6Validation : IValidation<WniosekP6Valid>
{
    public WniosekP6Validation(WniosekP6Valid valid)
    {
        Valid = valid ?? throw new ArgumentNullException(nameof(valid));
    }

    public WniosekP6Valid Valid { get; }
}
