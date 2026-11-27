using System;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace GUGiK.PZGiK.Gml;

public sealed class WnioskodawcaValidationHandler
    : IValidationHandler<WnioskodawcaValidation, WnioskodawcaValid>
{
    private readonly IMessageBus _bus;

    public WnioskodawcaValidationHandler()
        : this(new MessageBus())
    {
    }
    public WnioskodawcaValidationHandler(IMessageBus bus)
    {
        _bus = bus ?? throw new ArgumentNullException(nameof(bus));
    }

    public async Task<WnioskodawcaValid> Handle(WnioskodawcaValidation validation)
    {
        ArgumentNullException.ThrowIfNull(validation);

        WnioskodawcaValid v = validation.Valid;

        var rodzajWnioskodawcy = v.RodzajWnioskodawcy.Value;
        if (rodzajWnioskodawcy is null)
        {
            v.RodzajWnioskodawcy.SetFail("Nie podano rodzaju wnioskodawcy.", CodeValidation.MissingData);
        }
        else
        {
            switch (rodzajWnioskodawcy)
            {
                case RodzajWnioskodawcy.OsobaFizyczna:
                    {
                        OsobaRules.Apply(v, v.WymagajImieNazwiskoIPesel);

                        v.RodzajWnioskodawcy.SetPass();

                        break;
                    }

                case RodzajWnioskodawcy.OsobaPrawna:
                    {
                        if (v.Nazwa.Value is null)
                        {
                            v.Nazwa.SetFail("Brak nazwy wnioskodawcy", CodeValidation.MissingData);
                        }

                        if (string.IsNullOrWhiteSpace(v.Regon.Value))
                        {
                            v.Regon.SetFail("Brak numeru REGON.", CodeValidation.MissingData);
                        }
                        else if (CommonRegexPatterns.IsValidRegon(v.Regon.Value) == false)
                        {
                            v.Regon.SetFail("Nieprawidłowy format numeru REGON.", CodeValidation.InvalidFormat);
                        }
                        else
                        {
                            v.Regon.SetPass();
                        }

                        v.RodzajWnioskodawcy.SetPass();

                        break;
                    }

                default:
                    {
                        v.RodzajWnioskodawcy.SetFail("Nieznany rodzaj wnioskodawcy.", CodeValidation.InvalidData);
                        break;
                    }
            }
        }

        if (v.Adres.Value is null)
        {
            v.Adres.SetFail("Nie podano adresu wnioskodawcy.", CodeValidation.MissingData);
        }
        else
        {
            await _bus.SendAsync(new AdresValidation(v.Adres.Value))
                .ConfigureAwait(false);

            v.Adres.SetStatus();
        }

        v.SetStatus();

        return v;
    }
}
