namespace GUGiK.PZGiK.Gml;

public sealed class WniosekCommandHandler
    : BaseSerializerCommandHandler, ICommandHandler<WniosekCommand, Wniosek>
{
    public WniosekCommandHandler(IMessageBus bus) : base(bus) { }

    public async Task Handle(WniosekCommand command)
    {
        var w = command.XmlWriter;
        var s = command.Settings;
        var r = command.Request;

        string p = s.PrefixWnp;
        string ns = WnpNamespace.Wnp;

        await GmlPropertyWriter.StartClassAsync<Wniosek>(w, p, ns)
            .ConfigureAwait(false);

        foreach (var kv in s.Namespaces)
        {
            await w.WriteAttributeStringAsync("xmlns", kv.Key, null, kv.Value)
                .ConfigureAwait(false);
        }

        if (!string.IsNullOrEmpty(s.SchemaLocation))
        {
            await w.WriteAttributeStringAsync("xsi", "schemaLocation", null, s.SchemaLocation)
                .ConfigureAwait(false);
        }

        await GmlPropertyWriter.WriteStringPropIfNotNullAsync(w, p, ns, r, x => x.WewnetrznyId)
            .ConfigureAwait(false);

        if (r.WniosekP != null)
        {
            await GmlPropertyWriter.StartObjectPropAsync<Wniosek, WniosekP?>(w, p, ns, x => x.WniosekP)
                .ConfigureAwait(false);

            await MessageBus.SendAsync(new WniosekPCommand(w, r.WniosekP, s))
                .ConfigureAwait(false);

            await w.WriteEndElementAsync().ConfigureAwait(false);
        }

        if (r.WniosekEGiB != null)
        {
            await GmlPropertyWriter.StartObjectPropAsync<Wniosek, WniosekEGiB?>(w, p, ns, x => x.WniosekEGiB)
                .ConfigureAwait(false);

            await MessageBus.SendAsync(new WniosekEGiBCommand(w, r.WniosekEGiB, s))
                .ConfigureAwait(false);

            await w.WriteEndElementAsync().ConfigureAwait(false);
        }

        await w.WriteEndElementAsync().ConfigureAwait(false);
    }
}
