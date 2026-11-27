using System.Linq.Expressions;
namespace GUGiK.PZGiK.Gml;

public sealed class WniosekP2346DaneIdentyfikujaceObszarCommandHandler
    : BaseSerializerCommandHandler, ICommandHandler<WniosekP2346DaneIdentyfikujaceObszarCommand, WniosekP2346DaneIdentyfikujaceObszar>
{
    public WniosekP2346DaneIdentyfikujaceObszarCommandHandler(IMessageBus bus) : base(bus)
    {
    }

    public async Task Handle(WniosekP2346DaneIdentyfikujaceObszarCommand command)
    {
        var w = command.XmlWriter;
        var s = command.Settings;
        var r = command.Request;

        string p = s.PrefixWnp;
        string ns = WnpNamespace.Wnp;

        Task EnumOpt<TEnum>(Expression<Func<WniosekP2346DaneIdentyfikujaceObszar, TEnum?>> expr) where TEnum : struct, Enum
        {
            return GmlPropertyWriter.WriteEnumPropIfNotNullAsync<WniosekP2346DaneIdentyfikujaceObszar, TEnum>(w, p, ns, r, expr);
        }

        await GmlPropertyWriter.StartClassAsync<WniosekP2346DaneIdentyfikujaceObszar>(w, p, ns)
            .ConfigureAwait(false);

        await DaneIdentyfikujaceObszarSerializer.WriteBaseAsync(w, s, r)
            .ConfigureAwait(false);

        await EnumOpt<WniosekP2346RodzajDanychIdentyfikujacychObszar>(x => x.RodzajDanychIdentyfikujacychObszar)
            .ConfigureAwait(false);

        await EndAsync(w)
            .ConfigureAwait(false);
    }
}
