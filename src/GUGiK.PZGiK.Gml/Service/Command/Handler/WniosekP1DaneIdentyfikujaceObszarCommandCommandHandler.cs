using System.Linq.Expressions;

namespace GUGiK.PZGiK.Gml;

public sealed class WniosekP1DaneIdentyfikujaceObszarCommandHandler
    : BaseSerializerCommandHandler,
      ICommandHandler<WniosekP1DaneIdentyfikujaceObszarCommand, WniosekP1DaneIdentyfikujaceObszar>
{
    public WniosekP1DaneIdentyfikujaceObszarCommandHandler(IMessageBus bus) : base(bus) { }

    public async Task Handle(WniosekP1DaneIdentyfikujaceObszarCommand command)
    {
        var w = command.XmlWriter;
        var s = command.Settings;
        var r = command.Request;

        string p = s.PrefixWnp;
        string ns = WnpNamespace.Wnp;

        Task Str(Expression<Func<WniosekP1DaneIdentyfikujaceObszar, string?>> expr)
            => GmlPropertyWriter.WriteStringPropIfNotNullAsync(w, p, ns, r, expr);

        Task EnumOpt<TEnum>(Expression<Func<WniosekP1DaneIdentyfikujaceObszar, TEnum?>> expr)
            where TEnum : struct, Enum
            => GmlPropertyWriter.WriteEnumPropIfNotNullAsync<WniosekP1DaneIdentyfikujaceObszar, TEnum>(w, p, ns, r, expr);

        await GmlPropertyWriter.StartClassAsync<WniosekP1DaneIdentyfikujaceObszar>(w, p, ns)
            .ConfigureAwait(false);

        await DaneIdentyfikujaceObszarSerializer.WriteBaseAsync(w, s, r)
            .ConfigureAwait(false);

        await EnumOpt<WniosekP1RodzajDanychIdentyfikujacychObszar>(x => x.RodzajDanychIdentyfikujacychObszar)
            .ConfigureAwait(false);

        await Str(x => x.GodloArkuszaMapy)
            .ConfigureAwait(false);

        await EndAsync(w)
            .ConfigureAwait(false);
    }
}
