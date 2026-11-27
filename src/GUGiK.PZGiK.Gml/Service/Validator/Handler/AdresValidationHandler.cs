using System;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace GUGiK.PZGiK.Gml;

public sealed partial class AdresValidationHandler
    : IValidationHandler<AdresValidation, AdresValid>
{
    public Task<AdresValid> Handle(AdresValidation validation)
    {
        ArgumentNullException.ThrowIfNull(validation);

        AdresValid v = validation.Valid;

        if (v.Miejscowosc.Value is null)
        {
            v.Miejscowosc.SetFail("Nie podano miejscowości.", CodeValidation.MissingData);
        }
        else
        {
            v.Miejscowosc.SetPass();
        }

        if (v.KodPocztowy.Value is null)
        {
            v.KodPocztowy.SetFail("Nie podano kodu pocztowego.", CodeValidation.MissingData);
        }
        else
        {
            if (CommonRegexPatterns.IsValidKodPocztowy(v.KodPocztowy.Value))
            {
                v.KodPocztowy.SetPass();
            }
            else
            {
                v.KodPocztowy.SetFail("Nieprawidłowy format kodu pocztowego.", CodeValidation.InvalidData);
            }
        }

        if(v.Ulica.Value is not null)
        {
            v.Ulica.SetPass();
        }

        if(v.NumerBudynku.Value is null)
        {
           v.NumerBudynku.SetFail("Nie podano numeru budynku.", CodeValidation.MissingData);
        }
        else
        {
            v.NumerBudynku.SetPass();
        }

        if (v.NumerLokalu.Value is not null)
        {
            v.NumerLokalu.SetPass();
        }

        if(v.EDoreczenie.Value is not null)
        {
            if (CommonRegexPatterns.IsValidEDoreczenie(v.EDoreczenie.Value))
            {
                v.EDoreczenie.SetPass();
            }
            else
            {
                v.EDoreczenie.SetFail("Nieprawidłowy format e-doręczenia.", CodeValidation.InvalidData);
            }
        }

        v.SetStatus();

        return Task.FromResult(v);
    }
}
