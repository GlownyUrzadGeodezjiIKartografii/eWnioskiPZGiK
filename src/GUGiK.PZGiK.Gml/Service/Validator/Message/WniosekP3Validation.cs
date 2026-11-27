namespace GUGiK.PZGiK.Gml;

public sealed class WniosekP3Validation : IValidation<WniosekP3Valid>
{
    public WniosekP3Validation(WniosekP3Valid valid)
    {
        Valid = valid ?? throw new ArgumentNullException(nameof(valid));
    }

    public WniosekP3Valid Valid { get; }
}
