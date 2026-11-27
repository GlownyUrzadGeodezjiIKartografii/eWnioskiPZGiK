namespace GUGiK.PZGiK.Gml;

public sealed class WniosekEGiBValidation : IValidation<WniosekEGiBValid>
{
    public WniosekEGiBValidation(WniosekEGiBValid valid)
    {
        Valid = valid ?? throw new ArgumentNullException(nameof(valid));
    }

    public WniosekEGiBValid Valid { get; }
}
