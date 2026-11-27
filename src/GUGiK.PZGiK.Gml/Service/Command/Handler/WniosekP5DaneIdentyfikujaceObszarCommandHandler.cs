using System.Linq.Expressions;
namespace GUGiK.PZGiK.Gml;

public sealed class WniosekP5DaneIdentyfikujaceObszarCommandHandler
    : BaseSerializerCommandHandler, ICommandHandler<WniosekP5DaneIdentyfikujaceObszarCommand, WniosekP5DaneIdentyfikujaceObszar>
{
    public WniosekP5DaneIdentyfikujaceObszarCommandHandler(IMessageBus bus) : base(bus)
    {
    }

    public async Task Handle(WniosekP5DaneIdentyfikujaceObszarCommand command)
    {
        var w = command.XmlWriter;
        var s = command.Settings;
        var r = command.Request;

        string p = s.PrefixWnp;
        string ns = WnpNamespace.Wnp;

        Task EnumOpt<TEnum>(Expression<Func<WniosekP5DaneIdentyfikujaceObszar, TEnum?>> expr) where TEnum : struct, Enum
        {
            return GmlPropertyWriter.WriteEnumPropIfNotNullAsync<WniosekP5DaneIdentyfikujaceObszar, TEnum>(w, p, ns, r, expr);
        }

        Task StrOpt(Expression<Func<WniosekP5DaneIdentyfikujaceObszar, string?>> expr)
        {
            return GmlPropertyWriter.WriteStringPropIfNotNullAsync(w, p, ns, r, expr);
        }

        Task StrList(Expression<Func<WniosekP5DaneIdentyfikujaceObszar, IList<string>>> expr)
        {
            return GmlPropertyWriter.WriteStringListPropAsync(w, p, ns, r, expr);
        }

        await GmlPropertyWriter.StartClassAsync<WniosekP5DaneIdentyfikujaceObszar>(w, p, ns)
            .ConfigureAwait(false);

        await StrList(x => x.JednostkiPodzialuTerytKraju)
            .ConfigureAwait(false);

        await StrList(x => x.JednostkiPodzialuDlaCelowEGiB)
            .ConfigureAwait(false);

        await StrOpt(x => x.DodatkoweWyjasnienia)
            .ConfigureAwait(false);

        await EnumOpt<WniosekP5RodzajDanychIdentyfikujacychObszar>(x => x.RodzajDanychIdentyfikujacychObszar)
            .ConfigureAwait(false);

        await EndAsync(w)
            .ConfigureAwait(false);
    }
}
