namespace GUGiK.PZGiK.Gml;

public sealed class OsobaDoKontaktuValidation : IValidation<OsobaDoKontaktuValid>
{
    public OsobaDoKontaktuValidation(OsobaDoKontaktuValid valid)
    {
        Valid = valid ?? throw new ArgumentNullException(nameof(valid));
    }

    public OsobaDoKontaktuValid Valid { get; }
}
