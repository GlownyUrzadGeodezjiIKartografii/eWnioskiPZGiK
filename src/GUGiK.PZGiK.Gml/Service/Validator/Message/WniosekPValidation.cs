namespace GUGiK.PZGiK.Gml;

public sealed class WniosekPValidation : IValidation<WniosekPValid>
{
    public WniosekPValidation(WniosekPValid valid)
    {
        Valid = valid ?? throw new ArgumentNullException(nameof(valid));
    }

    public WniosekPValid Valid { get; }
}
