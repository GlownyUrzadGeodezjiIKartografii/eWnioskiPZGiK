using System.Linq.Expressions;
namespace GUGiK.PZGiK.Gml;

public sealed class WnioskodawcaCommandHandler
    : BaseSerializerCommandHandler, ICommandHandler<WnioskodawcaCommand, Wnioskodawca>
{
    public WnioskodawcaCommandHandler(IMessageBus bus) : base(bus)
    {
    }

    public async Task Handle(WnioskodawcaCommand command)
    {
        var w = command.XmlWriter;
        var s = command.Settings;
        var r = command.Request;

        string p = s.PrefixWnp;
        string ns = WnpNamespace.Wnp;

        Task Str(Expression<Func<Wnioskodawca, string?>> expr)
        {
            return GmlPropertyWriter.WriteStringPropIfNotNullAsync(w, p, ns, r, expr);
        }

        Task EnumOpt<TEnum>(Expression<Func<Wnioskodawca, TEnum?>> expr) where TEnum : struct, Enum
        {
            return GmlPropertyWriter.WriteEnumPropIfNotNullAsync<Wnioskodawca, TEnum>(w, p, ns, r, expr);
        }

        await GmlPropertyWriter.StartClassAsync<Wnioskodawca>(w, p, ns)
            .ConfigureAwait(false);

        await Str(x => x.Imie)
            .ConfigureAwait(false);

        await Str(x => x.Nazwisko)
            .ConfigureAwait(false);

        await Str(x => x.Nazwa)
            .ConfigureAwait(false);

        await EnumOpt<RodzajWnioskodawcy>(x => x.RodzajWnioskodawcy)
            .ConfigureAwait(false);

        if (r.Adres != null)
        {
            await GmlPropertyWriter.StartObjectPropAsync<Wnioskodawca, Adres?>(w, p, ns, x => x.Adres)
                .ConfigureAwait(false);

            await MessageBus.SendAsync(new AdresCommand(w, r.Adres, s))
                .ConfigureAwait(false);

            await EndAsync(w)
                .ConfigureAwait(false);
        }

        await Str(x => x.Pesel)
            .ConfigureAwait(false);

        await Str(x => x.Regon)
            .ConfigureAwait(false);

        await Str(x => x.NrTelefonu)
            .ConfigureAwait(false);

        await Str(x => x.Email)
            .ConfigureAwait(false);

        await EndAsync(w)
            .ConfigureAwait(false);
    }
}
