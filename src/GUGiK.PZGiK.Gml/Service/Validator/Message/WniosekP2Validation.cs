namespace GUGiK.PZGiK.Gml;

public sealed class WniosekP2Validation : IValidation<WniosekP2Valid>
{
    public WniosekP2Validation(WniosekP2Valid valid)
    {
        Valid = valid ?? throw new ArgumentNullException(nameof(valid));
    }

    public WniosekP2Valid Valid { get; }
}
