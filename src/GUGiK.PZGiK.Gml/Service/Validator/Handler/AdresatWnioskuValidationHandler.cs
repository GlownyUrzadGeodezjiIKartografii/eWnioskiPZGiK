using System;
using System.Text;
using System.Threading.Tasks;

namespace GUGiK.PZGiK.Gml;

public sealed class AdresatWnioskuValidationHandler
    : IValidationHandler<AdresatWnioskuValidation, AdresatWnioskuValid>
{
    private readonly IMessageBus _bus;

    public AdresatWnioskuValidationHandler()
        : this(new MessageBus())
    {
    }
    public AdresatWnioskuValidationHandler(IMessageBus bus)
    {
        _bus = bus ?? throw new ArgumentNullException(nameof(bus));
    }

    public async Task<AdresatWnioskuValid> Handle(AdresatWnioskuValidation validation)
    {
        ArgumentNullException.ThrowIfNull(validation);

        AdresatWnioskuValid v = validation.Valid;

        var rodzajAdresata = v.RodzajAdresata.Value;
        if (rodzajAdresata is null)
        {
            v.RodzajAdresata.SetFail("Rodzaj adresata jest wymagany.", CodeValidation.MissingData);
        }
        else
        {
            v.RodzajAdresata.SetPass();
        }

        if (v.Teryt.Value is null)
        {
            v.Teryt.SetFail("Teryt jest wymagany.", CodeValidation.MissingData);
        }
        else
        {
            v.Teryt.SetPass();
        }

        if (v.NazwaOrganu.Value?.HasValue() != true &&
           v.NazwaJednostkiOrganizacyjnej.Value?.HasValue() != true)
        {
            v.NazwaOrganu.SetFail("Nazwa organu lub jednostki organizacyjnej jest wymagana.", CodeValidation.MissingData);
            v.NazwaOrganu.SetFail("Nazwa organu lub jednostki organizacyjnej jest wymagana.", CodeValidation.MissingData);
        }
        else if (rodzajAdresata is not null)
        {
            switch (rodzajAdresata.Value)
            {
                case RodzajAdresata.Organ:
                    {
                        if(v.NazwaOrganu.Value?.HasValue() != true)
                        {
                            v.NazwaOrganu.SetFail("Nazwa organu jest wymagana dla rodzaju adresata 'Organ'.", CodeValidation.MissingData);
                        }
                        else
                        {
                            v.NazwaOrganu.SetPass();
                        }
                        break;
                    }

                case RodzajAdresata.JednostkaOrganizacyjna:
                    {
                        if (v.NazwaJednostkiOrganizacyjnej.Value?.HasValue() != true)
                        {
                            v.NazwaJednostkiOrganizacyjnej.SetFail("Nazwa jednostki organizacyjnej jest wymafana dla rodzaju adresata 'JednostkaOrganizacyjna'.", CodeValidation.MissingData);
                        }
                        else
                        {
                            v.NazwaJednostkiOrganizacyjnej.SetPass();
                        }
                        break;
                    }

                default:
                    break;
            }
        }

        if (v.Adres.Value is null)
        {
            v.Adres.SetFail("Nie podano adresu.", CodeValidation.MissingData);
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
