namespace GUGiK.PZGiK.Gml;

public sealed class WniosekValidation : IValidation<WniosekValid>
{
    public WniosekValidation(WniosekValid valid)
    {
        Valid = valid ?? throw new ArgumentNullException(nameof(valid));
    }

    public WniosekValid Valid { get; }
}
