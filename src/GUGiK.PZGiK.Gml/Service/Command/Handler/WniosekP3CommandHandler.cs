using System.Linq.Expressions;
namespace GUGiK.PZGiK.Gml;

public sealed class WniosekP3CommandHandler : BaseSerializerCommandHandler, ICommandHandler<WniosekP3Command, WniosekP3>
{
    public WniosekP3CommandHandler(IMessageBus bus) : base(bus)
    {
    }

    public async Task Handle(WniosekP3Command command)
    {
        var w = command.XmlWriter;
        var s = command.Settings;
        var r = command.Request;

        string p = s.PrefixWnp;
        string ns = WnpNamespace.Wnp;

        Task Str(Expression<Func<WniosekP3, string?>> expr)
        {
            return GmlPropertyWriter.WriteStringPropIfNotNullAsync(w, p, ns, r, expr);
        }

        Task EnumOpt<TEnum>(Expression<Func<WniosekP3, TEnum?>> expr) where TEnum : struct, Enum
        {
            return GmlPropertyWriter.WriteEnumPropIfNotNullAsync<WniosekP3, TEnum>(w, p, ns, r, expr);
        }

        Task EnumList<TEnum>(Expression<Func<WniosekP3, List<TEnum>>> expr) where TEnum : struct, Enum
        {
            return GmlPropertyWriter.WriteEnumListPropAsync<WniosekP3, TEnum, List<TEnum>>(w, p, ns, r, expr);
        }

        await GmlPropertyWriter.StartClassAsync<WniosekP3>(w, p, ns)
            .ConfigureAwait(false);

        await EnumOpt<WniosekP3ZakresBazyGESUT>(x => x.ZakresBazy)
            .ConfigureAwait(false);

        await EnumList<WniosekP3WybranaKlasaGESUT>(x => x.WybraneKlasy)
            .ConfigureAwait(false);

        if (r.DaneIdentyfikujaceObszar != null)
        {
            await GmlPropertyWriter.StartObjectPropAsync<WniosekP3, WniosekP2346DaneIdentyfikujaceObszar?>(w, p, ns, x => x.DaneIdentyfikujaceObszar)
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
