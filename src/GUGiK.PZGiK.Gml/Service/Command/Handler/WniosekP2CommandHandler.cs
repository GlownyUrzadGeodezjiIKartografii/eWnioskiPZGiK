using System.Linq.Expressions;
namespace GUGiK.PZGiK.Gml;

public sealed class WniosekP2CommandHandler : BaseSerializerCommandHandler, ICommandHandler<WniosekP2Command, WniosekP2>
{
    public WniosekP2CommandHandler(IMessageBus bus) : base(bus)
    {
    }

    public async Task Handle(WniosekP2Command command)
    {
        var w = command.XmlWriter;
        var s = command.Settings;
        var r = command.Request;

        string p = s.PrefixWnp;
        string ns = WnpNamespace.Wnp;

        Task Str(Expression<Func<WniosekP2, string?>> expr)
        {
            return GmlPropertyWriter.WriteStringPropIfNotNullAsync(w, p, ns, r, expr);
        }

        Task EnumOpt<TEnum>(Expression<Func<WniosekP2, TEnum?>> expr) where TEnum : struct, Enum
        {
            return GmlPropertyWriter.WriteEnumPropIfNotNullAsync<WniosekP2, TEnum>(w, p, ns, r, expr);
        }

        Task EnumList<TEnum>(Expression<Func<WniosekP2, IList<TEnum>>> expr) where TEnum : struct, Enum
        {
            return GmlPropertyWriter.WriteEnumListPropAsync<WniosekP2, TEnum>(w, p, ns, r, expr);
        }

        await GmlPropertyWriter.StartClassAsync<WniosekP2>(w, p, ns)
            .ConfigureAwait(false);

        await EnumOpt<WniosekP2ZbiorDanychEGiB>(x => x.ZbiorDanych)
            .ConfigureAwait(false);

        await EnumList<WniosekP2WybranyObiektEGiB>(x => x.WybraneObiekty)
            .ConfigureAwait(false);

        await EnumOpt<WniosekP2ZakresEGiB>(x => x.ZakresDzialkiEwidencyjne)
            .ConfigureAwait(false);

        await EnumOpt<WniosekP2ZakresEGiB>(x => x.ZakresBudynki)
            .ConfigureAwait(false);

        await GmlPropertyWriter.WriteEnumPropIfNotNullAsync<WniosekP2, WniosekP2WnioskodawcaInteres>(w, p, ns, r, x => x.WnioskodawcaInteres);

        await GmlPropertyWriter.WriteStringPropIfNotNullAsync(w, p, ns, r, x => x.InteresPrawnyWynikajacyZ);
        await GmlPropertyWriter.WriteStringPropIfNotNullAsync(w, p, ns, r, x => x.InteresPrawnyWZwiazkuZ);

        if (r.DaneIdentyfikujaceObszar != null)
        {
            await GmlPropertyWriter.StartObjectPropAsync<WniosekP2, WniosekP2346DaneIdentyfikujaceObszar?>(w, p, ns, x => x.DaneIdentyfikujaceObszar)
                .ConfigureAwait(false);

            await MessageBus.SendAsync(new WniosekP2346DaneIdentyfikujaceObszarCommand(w, r.DaneIdentyfikujaceObszar, s))
                .ConfigureAwait(false);

            await EndAsync(w)
                .ConfigureAwait(false);
        }

        await Str(x => x.DodatkoweWyjasnienia)
            .ConfigureAwait(false);

        await EndAsync(w)
            .ConfigureAwait(false);
    }
}
