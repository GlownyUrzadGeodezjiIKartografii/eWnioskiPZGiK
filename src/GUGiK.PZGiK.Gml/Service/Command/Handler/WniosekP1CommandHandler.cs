using System.Linq.Expressions;
namespace GUGiK.PZGiK.Gml;

public sealed class WniosekP1CommandHandler : BaseSerializerCommandHandler, ICommandHandler<WniosekP1Command, WniosekP1>
{
    public WniosekP1CommandHandler(IMessageBus bus) : base(bus)
    {
    }

    public async Task Handle(WniosekP1Command command)
    {
        var w = command.XmlWriter;
        var s = command.Settings;
        var r = command.Request;

        string p = s.PrefixWnp;
        string ns = WnpNamespace.Wnp;

        Task Str(Expression<Func<WniosekP1, string?>> expr)
        {
            return GmlPropertyWriter.WriteStringPropIfNotNullAsync(w, p, ns, r, expr);
        }

        Task IntOpt(Expression<Func<WniosekP1, int?>> expr)
        {
            return GmlPropertyWriter.WriteIntPropIfNotNullAsync(w, p, ns, r, expr);
        }

        Task EnumOpt<TEnum>(Expression<Func<WniosekP1, TEnum?>> expr) where TEnum : struct, Enum
        {
            return GmlPropertyWriter.WriteEnumPropIfNotNullAsync<WniosekP1, TEnum>(w, p, ns, r, expr);
        }

        await GmlPropertyWriter.StartClassAsync<WniosekP1>(w, p, ns)
            .ConfigureAwait(false);

        await EnumOpt<WniosekP1RodzajMapy>(x => x.RodzajMapy)
            .ConfigureAwait(false);

        await EnumOpt<WniosekP1PostacMapy>(x => x.PostacMapy)
            .ConfigureAwait(false);

        await IntOpt(x => x.LiczbaEgzemplarzyMapyDrukowanej)
            .ConfigureAwait(false);

        await EnumOpt<WniosekP1SkalaMapy>(x => x.SkalaMapy)
            .ConfigureAwait(false);

        await EnumOpt<WniosekP1FormatWydrukuMapy>(x => x.FormatWydrukuMapy)
            .ConfigureAwait(false);

        await EnumOpt<WniosekP1KolorystykaWydrukuMapy>(x => x.KolorystykaWydrukuMapy)
            .ConfigureAwait(false);

        if (r.DaneIdentyfikujaceObszar != null)
        {
            await GmlPropertyWriter.StartObjectPropAsync<WniosekP1, WniosekP1DaneIdentyfikujaceObszar?>(w, p, ns, x => x.DaneIdentyfikujaceObszar)
                .ConfigureAwait(false);

            await MessageBus.SendAsync(new WniosekP1DaneIdentyfikujaceObszarCommand(w, r.DaneIdentyfikujaceObszar, s))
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
