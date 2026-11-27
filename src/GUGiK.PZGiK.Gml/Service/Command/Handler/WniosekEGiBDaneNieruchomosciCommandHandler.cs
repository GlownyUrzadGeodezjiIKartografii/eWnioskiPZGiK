using System.Linq.Expressions;
namespace GUGiK.PZGiK.Gml;

public sealed class WniosekEGiBDaneNieruchomosciCommandHandler
    : BaseSerializerCommandHandler, ICommandHandler<WniosekEGiBDaneNieruchomosciCommand, WniosekEGiBDaneIdentyfikujaceNieruchomosc>
{
    public WniosekEGiBDaneNieruchomosciCommandHandler(IMessageBus bus) : base(bus) { }

    public async Task Handle(WniosekEGiBDaneNieruchomosciCommand command)
    {
        var w = command.XmlWriter;
        var s = command.Settings;
        var r = command.Request;

        string p = s.PrefixWnp;
        string ns = WnpNamespace.Wnp;

        Task WriteStr(Expression<Func<WniosekEGiBDaneIdentyfikujaceNieruchomosc, string?>> expr)
        {
            return GmlPropertyWriter.WriteStringPropIfNotNullAsync(w, p, ns, r, expr);
        }

        Task WriteList(Expression<Func<WniosekEGiBDaneIdentyfikujaceNieruchomosc, List<string>>> expr)
        {
            return GmlPropertyWriter.WriteStringListPropAsync(w, p, ns, r, expr);
        }

        await GmlPropertyWriter.StartClassAsync<WniosekEGiBDaneIdentyfikujaceNieruchomosc>(w, p, ns)
            .ConfigureAwait(false);

        await WriteStr(x => x.Powiat).ConfigureAwait(false);
        await WriteStr(x => x.Gmina).ConfigureAwait(false);
        await WriteStr(x => x.Obreb).ConfigureAwait(false);

        if (r.Adres != null)
        {
            await GmlPropertyWriter.StartObjectPropAsync<WniosekEGiBDaneIdentyfikujaceNieruchomosc, Adres?>(
                    w, p, ns, x => x.Adres)
                .ConfigureAwait(false);

            await MessageBus.SendAsync(new AdresCommand(w, r.Adres, s))
                .ConfigureAwait(false);

            await EndAsync(w).ConfigureAwait(false);
        }

        await WriteStr(x => x.NrJednostkiRejestrowej).ConfigureAwait(false);

        await WriteList(x => x.NumeryDzialekEwidencyjnych).ConfigureAwait(false);
        await WriteList(x => x.NumeryBudynkow).ConfigureAwait(false);
        await WriteList(x => x.NumeryLokali).ConfigureAwait(false);
        await WriteList(x => x.NumeryKw).ConfigureAwait(false);

        await EndAsync(w).ConfigureAwait(false);
    }
}
