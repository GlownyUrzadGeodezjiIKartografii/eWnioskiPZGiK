using System.Linq.Expressions;
namespace GUGiK.PZGiK.Gml;

public sealed class WniosekP6CommandHandler : BaseSerializerCommandHandler, ICommandHandler<WniosekP6Command, WniosekP6>
{
    public WniosekP6CommandHandler(IMessageBus bus) : base(bus)
    {
    }

    public async Task Handle(WniosekP6Command command)
    {
        var w = command.XmlWriter;
        var s = command.Settings;
        var r = command.Request;

        string p = s.PrefixWnp;
        string ns = WnpNamespace.Wnp;

        Task Str(Expression<Func<WniosekP6, string?>> expr)
        {
            return GmlPropertyWriter.WriteStringPropIfNotNullAsync(w, p, ns, r, expr);
        }

        Task IntOpt(Expression<Func<WniosekP6, int?>> expr)
        {
            return GmlPropertyWriter.WriteIntPropIfNotNullAsync(w, p, ns, r, expr);
        }

        Task EnumList<TEnum>(Expression<Func<WniosekP6, IList<TEnum>>> expr) where TEnum : struct, Enum
        {
            return GmlPropertyWriter.WriteEnumListPropAsync<WniosekP6, TEnum>(w, p, ns, r, expr);
        }

        await GmlPropertyWriter.StartClassAsync<WniosekP6>(w, p, ns)
            .ConfigureAwait(false);

        await EnumList<WniosekP6ZakresMaterialu>(x => x.ZakresyMaterialow)
            .ConfigureAwait(false);

        await Str(x => x.InneNiewymienione)
            .ConfigureAwait(false);

        await EnumList<WniosekP6PostacMaterialu>(x => x.PostacMaterialow)
            .ConfigureAwait(false);

        await IntOpt(x => x.LiczbaEgzemplarzy)
            .ConfigureAwait(false);

        if (r.DaneIdentyfikujaceObszar != null)
        {
            await GmlPropertyWriter.StartObjectPropAsync<WniosekP6, WniosekP2346DaneIdentyfikujaceObszar?>(w, p, ns, x => x.DaneIdentyfikujaceObszar)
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
