namespace GUGiK.PZGiK.Gml;

public sealed class AdresatWnioskuValidation : IValidation<AdresatWnioskuValid>
{
    public AdresatWnioskuValidation(AdresatWnioskuValid valid)
    {
        Valid = valid ?? throw new ArgumentNullException(nameof(valid));
    }

    public AdresatWnioskuValid Valid { get; }
}
