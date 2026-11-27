namespace GUGiK.PZGiK.Gml;

public sealed class WnioskodawcaValidation : IValidation<WnioskodawcaValid>
{
    public WnioskodawcaValidation(WnioskodawcaValid valid)
    {
        Valid = valid ?? throw new ArgumentNullException(nameof(valid));
    }

    public WnioskodawcaValid Valid { get; }
}
