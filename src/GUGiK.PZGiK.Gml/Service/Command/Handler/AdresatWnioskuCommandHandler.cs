using System.Linq.Expressions;
namespace GUGiK.PZGiK.Gml;

public sealed class AdresatWnioskuCommandHandler : BaseSerializerCommandHandler, ICommandHandler<AdresatWnioskuCommand, AdresatWniosku>
{
    public AdresatWnioskuCommandHandler(IMessageBus bus) : base(bus)
    {
    }

    public async Task Handle(AdresatWnioskuCommand command)
    {
        var w = command.XmlWriter;
        var s = command.Settings;
        var r = command.Request;

        string p = s.PrefixWnp;
        string ns = WnpNamespace.Wnp;

        Task Str(Expression<Func<AdresatWniosku, string?>> expr)
        {
            return GmlPropertyWriter.WriteStringPropIfNotNullAsync(w, p, ns, r, expr);
        }

        Task EnumOpt<TEnum>(Expression<Func<AdresatWniosku, TEnum?>> expr) where TEnum : struct, Enum
        {
            return GmlPropertyWriter.WriteEnumPropIfNotNullAsync<AdresatWniosku, TEnum>(w, p, ns, r, expr);
        }

        await GmlPropertyWriter.StartClassAsync<AdresatWniosku>(w, p, ns)
            .ConfigureAwait(false);

        await EnumOpt<RodzajAdresata>(x => x.RodzajAdresata)
            .ConfigureAwait(false);

        await Str(x => x.Teryt)
            .ConfigureAwait(false);

        await Str(x => x.NazwaOrganu)
            .ConfigureAwait(false);

        await Str(x => x.NazwaJednostkiOrganizacyjnej)
            .ConfigureAwait(false);

        if (r.Adres != null)
        {
            await GmlPropertyWriter.StartObjectPropAsync<AdresatWniosku, Adres?>(w, p, ns, x => x.Adres)
                .ConfigureAwait(false);

            await MessageBus.SendAsync(new AdresCommand(w, r.Adres, s))
                .ConfigureAwait(false);

            await EndAsync(w)
                .ConfigureAwait(false);
        }

        await EndAsync(w)
            .ConfigureAwait(false);
    }
}
