using System;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace GUGiK.PZGiK.Gml;

public sealed partial class OsobaDoKontaktuValidationHandler
    : IValidationHandler<OsobaDoKontaktuValidation, OsobaDoKontaktuValid>
{
    public Task<OsobaDoKontaktuValid> Handle(OsobaDoKontaktuValidation validation)
    {
        ArgumentNullException.ThrowIfNull(validation);

        OsobaDoKontaktuValid v = validation.Valid;

        if (v.Imie.Value?.HasValue() == true)
        {
            v.Imie.SetPass();
        }

        if(v.Nazwisko.Value?.HasValue() == true)
        {
            v.Nazwisko.SetPass();
        }

        if (v.Email.Value?.HasValue() == true)
        {
            if(CommonRegexPatterns.IsValidEmail(v.Email.Value))
            {
                v.Email.SetPass();
            }
            else
            {
                v.Email.SetFail("Niepoprawny format adresu email.");
            }
        }

        if(v.NrTelefonu.Value?.HasValue() == true)
        {
            if(CommonRegexPatterns.IsValidTel(v.NrTelefonu.Value))
            {
                v.NrTelefonu.SetPass();
            }
            else
            {
                v.NrTelefonu.SetFail("Niepoprawny format numeru telefonu.");
            }
        }

        return Task.FromResult(v);
    }
}
