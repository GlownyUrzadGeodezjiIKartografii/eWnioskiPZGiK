using System.Linq.Expressions;
namespace GUGiK.PZGiK.Gml;

public sealed class AdresCommandHandler : BaseSerializerCommandHandler, ICommandHandler<AdresCommand, Adres>
{
    public AdresCommandHandler(IMessageBus bus) : base(bus)
    {
    }

    public async Task Handle(AdresCommand command)
    {
        var w = command.XmlWriter;
        var s = command.Settings;
        var r = command.Request;

        string p = s.PrefixWnp;
        string ns = WnpNamespace.Wnp;

        Task Str(Expression<Func<Adres, string?>> expr)
        {
            return GmlPropertyWriter.WriteStringPropIfNotNullAsync(w, p, ns, r, expr);
        }

        await GmlPropertyWriter.StartClassAsync<Adres>(w, p, ns)
            .ConfigureAwait(false);

        await Str(x => x.Miejscowosc)
            .ConfigureAwait(false);

        await Str(x => x.KodPocztowy)
            .ConfigureAwait(false);

        await Str(x => x.Ulica)
            .ConfigureAwait(false);

        await Str(x => x.NumerBudynku)
            .ConfigureAwait(false);

        await Str(x => x.NumerLokalu)
            .ConfigureAwait(false);

        await Str(x => x.EDoreczenie)
            .ConfigureAwait(false);

        await EndAsync(w)
            .ConfigureAwait(false);
    }
}
