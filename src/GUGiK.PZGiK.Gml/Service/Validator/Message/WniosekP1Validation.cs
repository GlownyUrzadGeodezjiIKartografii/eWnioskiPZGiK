namespace GUGiK.PZGiK.Gml;

public sealed class WniosekP1Validation : IValidation<WniosekP1Valid>
{
    public WniosekP1Validation(WniosekP1Valid valid)
    {
        Valid = valid ?? throw new ArgumentNullException(nameof(valid));
    }

    public WniosekP1Valid Valid { get; }
}
