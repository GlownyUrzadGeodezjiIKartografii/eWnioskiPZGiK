using System.Linq.Expressions;
namespace GUGiK.PZGiK.Gml;

public sealed class WniosekP5CommandHandler : BaseSerializerCommandHandler, ICommandHandler<WniosekP5Command, WniosekP5>
{
    public WniosekP5CommandHandler(IMessageBus bus) : base(bus)
    {
    }

    public async Task Handle(WniosekP5Command command)
    {
        var w = command.XmlWriter;
        var s = command.Settings;
        var r = command.Request;

        string p = s.PrefixWnp;
        string ns = WnpNamespace.Wnp;

        Task Str(Expression<Func<WniosekP5, string?>> expr)
        {
            return GmlPropertyWriter.WriteStringPropIfNotNullAsync(w, p, ns, r, expr);
        }

        Task EnumOpt<TEnum>(Expression<Func<WniosekP5, TEnum?>> expr) where TEnum : struct, Enum
        {
            return GmlPropertyWriter.WriteEnumPropIfNotNullAsync<WniosekP5, TEnum>(w, p, ns, r, expr);
        }

        Task EnumList<TEnum>(Expression<Func<WniosekP5, IList<TEnum>>> expr) where TEnum : struct, Enum
        {
            return GmlPropertyWriter.WriteEnumListPropAsync<WniosekP5, TEnum>(w, p, ns, r, expr);
        }

        await GmlPropertyWriter.StartClassAsync<WniosekP5>(w, p, ns)
            .ConfigureAwait(false);

        await EnumList<WniosekP5KopiaRejestru>(x => x.KopieRejestrow)
            .ConfigureAwait(false);

        await EnumOpt<WniosekP5ZakresRejestru>(x => x.ZakresRejestru)
            .ConfigureAwait(false);

        await EnumList<WniosekP5KopiaKartoteki>(x => x.KopieKartotek)
            .ConfigureAwait(false);

        await EnumList<WniosekP5WykazSkorowidz>(x => x.WykazySkorowidze)
            .ConfigureAwait(false);

        await EnumList<WniosekP5PostacMaterialu>(x => x.PostacMaterialow)
            .ConfigureAwait(false);

        await GmlPropertyWriter.WriteEnumPropIfNotNullAsync<WniosekP5, WniosekP5WnioskodawcaInteres>(w, p, ns, r, x => x.WnioskodawcaInteres);

        await GmlPropertyWriter.WriteStringPropIfNotNullAsync(w, p, ns, r, x => x.InteresPrawnyWynikajacyZ);
        await GmlPropertyWriter.WriteStringPropIfNotNullAsync(w, p, ns, r, x => x.InteresPrawnyWZwiazkuZ);

        if (r.DaneIdentyfikujaceObszar != null)
        {
            await GmlPropertyWriter.StartObjectPropAsync<WniosekP5, WniosekP5DaneIdentyfikujaceObszar?>(w, p, ns, x => x.DaneIdentyfikujaceObszar)
                .ConfigureAwait(false);

            await MessageBus.SendAsync(new WniosekP5DaneIdentyfikujaceObszarCommand(w, r.DaneIdentyfikujaceObszar, s))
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
