namespace GUGiK.PZGiK.Gml;

public sealed class AdresValidation : IValidation<AdresValid>
{
    public AdresValidation(AdresValid valid)
    {
        Valid = valid ?? throw new ArgumentNullException(nameof(valid));
    }

    public AdresValid Valid { get; }
}
