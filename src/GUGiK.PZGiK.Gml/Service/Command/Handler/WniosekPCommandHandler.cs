using System.Linq.Expressions;

namespace GUGiK.PZGiK.Gml;

public sealed class WniosekPCommandHandler : BaseSerializerCommandHandler, ICommandHandler<WniosekPCommand, WniosekP>
{
    public WniosekPCommandHandler(IMessageBus bus) : base(bus) { }

    private async Task WriteSubsection(System.Xml.XmlWriter w, WniosekSerializerSettings s, WniosekP r)
    {
        string p = s.PrefixWnp;
        string ns = WnpNamespace.Wnp;

        if (r.WnioskiP1 != null && r.WnioskiP1.Count > 0)
        {
            foreach (var wniosekP1 in r.WnioskiP1)
            {
                await w.WriteStartElementAsync(p, GmlPropertyWriter.GetName<WniosekP, List<WniosekP1>>(x => x.WnioskiP1), ns);
                await MessageBus.SendAsync(new WniosekP1Command(w, wniosekP1, s));
                await w.WriteEndElementAsync();
            }
        }

        if (r.WnioskiP2 != null && r.WnioskiP2.Count > 0)
        {
            foreach (var wniosekP2 in r.WnioskiP2)
            {
                await w.WriteStartElementAsync(p, GmlPropertyWriter.GetName<WniosekP, List<WniosekP2>>(x => x.WnioskiP2), ns);
                await MessageBus.SendAsync(new WniosekP2Command(w, wniosekP2, s));
                await w.WriteEndElementAsync();
            }
        }

        if (r.WnioskiP3 != null && r.WnioskiP3.Count > 0)
        {
            foreach (var wniosekP3 in r.WnioskiP3)
            {
                await w.WriteStartElementAsync(p, GmlPropertyWriter.GetName<WniosekP, List<WniosekP3>>(x => x.WnioskiP3), ns);
                await MessageBus.SendAsync(new WniosekP3Command(w, wniosekP3, s));
                await w.WriteEndElementAsync();
            }
        }

        if (r.WnioskiP4 != null && r.WnioskiP4.Count > 0)
        {
            foreach (var wniosekP4 in r.WnioskiP4)
            {
                await w.WriteStartElementAsync(p, GmlPropertyWriter.GetName<WniosekP, List<WniosekP4>>(x => x.WnioskiP4), ns);
                await MessageBus.SendAsync(new WniosekP4Command(w, wniosekP4, s));
                await w.WriteEndElementAsync();
            }
        }

        if (r.WnioskiP5 != null && r.WnioskiP5.Count > 0)
        {
            foreach (var wniosekP5 in r.WnioskiP5)
            {
                await w.WriteStartElementAsync(p, GmlPropertyWriter.GetName<WniosekP, List<WniosekP5>>(x => x.WnioskiP5), ns);
                await MessageBus.SendAsync(new WniosekP5Command(w, wniosekP5, s));
                await w.WriteEndElementAsync();
            }
        }

        if (r.WnioskiP6 != null && r.WnioskiP6.Count > 0)
        {
            foreach (var wniosekP6 in r.WnioskiP6)
            {
                await w.WriteStartElementAsync(p, GmlPropertyWriter.GetName<WniosekP, List<WniosekP6>>(x => x.WnioskiP6), ns);
                await MessageBus.SendAsync(new WniosekP6Command(w, wniosekP6, s));
                await w.WriteEndElementAsync();
            }
        }
    }

    public async Task Handle(WniosekPCommand command)
    {
        var w = command.XmlWriter;
        var s = command.Settings;
        var r = command.Request;

        string p = s.PrefixWnp;
        string ns = WnpNamespace.Wnp;

        await GmlPropertyWriter.StartClassAsync<WniosekP>(w, p, ns).ConfigureAwait(false);

        if (r.Wnioskodawca != null)
        {
            await GmlPropertyWriter.StartObjectPropAsync<WniosekP, Wnioskodawca?>(w, p, ns, x => x.Wnioskodawca);
            await MessageBus.SendAsync(new WnioskodawcaCommand(w, r.Wnioskodawca, s));
            await EndAsync(w);
        }

        await GmlPropertyWriter.WriteStringPropIfNotNullAsync(w, p, ns, r, x => x.OznaczenieWniosku);

        await GmlPropertyWriter.WriteDateOnlyPropIfNotNullAsync(w, p, ns, r, x => x.Data);

        if (r.AdresatWniosku != null)
        {
            await GmlPropertyWriter.StartObjectPropAsync<WniosekP, AdresatWniosku?>(w, p, ns, x => x.AdresatWniosku);
            await MessageBus.SendAsync(new AdresatWnioskuCommand(w, r.AdresatWniosku, s));
            await EndAsync(w);
        }

        await GmlPropertyWriter.WriteStringPropIfNotNullAsync(w, p, ns, r, x => x.OznaczenieKancelaryjne);

        await GmlPropertyWriter.WriteEnumListPropAsync<WniosekP, WniosekPOkreslenieMaterialow>(w, p, ns, r, x => x.OkreslenieMaterialow);

        await GmlPropertyWriter.WriteEnumPropIfNotNullAsync<WniosekP, WniosekPCelPobraniaMaterialow>(w, p, ns, r, x => x.CelPobraniaMaterialow);

        if (r.OsobaWyznaczonaDoKontaktu != null)
        {
            await GmlPropertyWriter.StartObjectPropAsync<WniosekP, OsobaDoKontaktu?>(w, p, ns, x => x.OsobaWyznaczonaDoKontaktu);
            await MessageBus.SendAsync(new OsobaDoKontaktuCommand(w, r.OsobaWyznaczonaDoKontaktu, s));
            await EndAsync(w);
        }

        await GmlPropertyWriter.WriteEnumListPropAsync<WniosekP, WniosekPSposobUdostepnienia>(w, p, ns, r, x => x.SposobyUdostepnienia);

        if (r.WysylkaNaAdresInny != null)
        {
            await GmlPropertyWriter.StartObjectPropAsync<WniosekP, Adres?>(w, p, ns, x => x.WysylkaNaAdresInny);
            await MessageBus.SendAsync(new AdresCommand(w, r.WysylkaNaAdresInny, s));
            await EndAsync(w);
        }

        await GmlPropertyWriter.WriteStringPropIfNotNullAsync(w, p, ns, r, x => x.EmailDoWysylki);

        await GmlPropertyWriter.WriteStringPropIfNotNullAsync(w, p, ns, r, x => x.InnySposobOdbioru);

        await GmlPropertyWriter.WriteBoolPropIfNotNullAsync(w, p, ns, r, x => x.NosnikWnioskodawcyOdbiorOsobisty);

        await GmlPropertyWriter.WriteBoolPropIfNotNullAsync(w, p, ns, r, x => x.NosnikWnioskodawcyWskazanyAdres);

        await GmlPropertyWriter.WriteStringPropIfNotNullAsync(w, p, ns, r, x => x.DodatkoweWyjasnienia);

        await WriteSubsection(w, s, r);

        await EndAsync(w);
    }
}
