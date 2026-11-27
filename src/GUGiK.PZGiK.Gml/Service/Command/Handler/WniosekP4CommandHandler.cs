using System.Linq.Expressions;
namespace GUGiK.PZGiK.Gml;

public sealed class WniosekP4CommandHandler : BaseSerializerCommandHandler, ICommandHandler<WniosekP4Command, WniosekP4>
{
    public WniosekP4CommandHandler(IMessageBus bus) : base(bus)
    {
    }

    public async Task Handle(WniosekP4Command command)
    {
        var w = command.XmlWriter;
        var s = command.Settings;
        var r = command.Request;

        string p = s.PrefixWnp;
        string ns = WnpNamespace.Wnp;

        Task Str(Expression<Func<WniosekP4, string?>> expr)
        {
            return GmlPropertyWriter.WriteStringPropIfNotNullAsync(w, p, ns, r, expr);
        }

        Task EnumOpt<TEnum>(Expression<Func<WniosekP4, TEnum?>> expr) where TEnum : struct, Enum
        {
            return GmlPropertyWriter.WriteEnumPropIfNotNullAsync<WniosekP4, TEnum>(w, p, ns, r, expr);
        }

        Task EnumList<TEnum>(Expression<Func<WniosekP4, List<TEnum>>> expr) where TEnum : struct, Enum
        {
            return GmlPropertyWriter.WriteEnumListPropAsync<WniosekP4, TEnum, List<TEnum>>(w, p, ns, r, expr);
        }

        await GmlPropertyWriter.StartClassAsync<WniosekP4>(w, p, ns)
            .ConfigureAwait(false);

        await EnumOpt<WniosekP4ZakresBazyBDOT500>(x => x.ZakresBazy)
            .ConfigureAwait(false);

        await EnumList<WniosekP4WybranyZbiorDanychBDOT500>(x => x.WybraneZbiory)
            .ConfigureAwait(false);

        if (r.DaneIdentyfikujaceObszar != null)
        {
            await GmlPropertyWriter.StartObjectPropAsync<WniosekP4, WniosekP2346DaneIdentyfikujaceObszar?>(w, p, ns, x => x.DaneIdentyfikujaceObszar)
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
