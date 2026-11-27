namespace GUGiK.PZGiK.Gml;

public sealed class WniosekEGiBCommandHandler
    : BaseSerializerCommandHandler, ICommandHandler<WniosekEGiBCommand, WniosekEGiB>
{
    public WniosekEGiBCommandHandler(IMessageBus bus) : base(bus) { }

    public async Task Handle(WniosekEGiBCommand command)
    {
        var w = command.XmlWriter;
        var s = command.Settings;
        var r = command.Request;

        string p = s.PrefixWnp;
        string ns = WnpNamespace.Wnp;

        await GmlPropertyWriter.StartClassAsync<WniosekEGiB>(w, p, ns).ConfigureAwait(false);

        if (r.Wnioskodawca != null)
        {
            await GmlPropertyWriter.StartObjectPropAsync<WniosekEGiB, Wnioskodawca?>(w, p, ns, x => x.Wnioskodawca);
            await MessageBus.SendAsync(new WnioskodawcaCommand(w, r.Wnioskodawca, s));
            await EndAsync(w);
        }

        await GmlPropertyWriter.WriteStringPropIfNotNullAsync(w, p, ns, r, x => x.OznaczenieWniosku);

        await GmlPropertyWriter.WriteDateOnlyPropIfNotNullAsync(w, p, ns, r, x => x.Data);

        if (r.AdresatWniosku != null)
        {
            await GmlPropertyWriter.StartObjectPropAsync<WniosekEGiB, AdresatWniosku?>(w, p, ns, x => x.AdresatWniosku);
            await MessageBus.SendAsync(new AdresatWnioskuCommand(w, r.AdresatWniosku, s));
            await EndAsync(w);
        }

        await GmlPropertyWriter.WriteStringPropIfNotNullAsync(w, p, ns, r, x => x.OznaczenieKancelaryjne);

        await GmlPropertyWriter.WriteEnumListPropAsync<WniosekEGiB, WniosekEGiBPrzedmiotWniosku>(w, p, ns, r, x => x.PrzedmiotyWniosku);

        if (r.DaneIdentyfikujaceNieruchomosc != null)
        {
            await GmlPropertyWriter.StartObjectPropAsync<WniosekEGiB, WniosekEGiBDaneIdentyfikujaceNieruchomosc?>(w, p, ns, x => x.DaneIdentyfikujaceNieruchomosc);
            await MessageBus.SendAsync(new WniosekEGiBDaneNieruchomosciCommand(w, r.DaneIdentyfikujaceNieruchomosc, s));
            await EndAsync(w);
        }

        await GmlPropertyWriter.WriteEnumPropIfNotNullAsync<WniosekEGiB, WniosekEGiBWnioskodawcaInteres>(w, p, ns, r, x => x.WnioskodawcaInteres);

        await GmlPropertyWriter.WriteStringPropIfNotNullAsync(w, p, ns, r, x => x.InteresPrawnyWynikajacyZ);
        await GmlPropertyWriter.WriteStringPropIfNotNullAsync(w, p, ns, r, x => x.InteresPrawnyWZwiazkuZ);

        if (r.OsobaWyznaczonaDoKontaktu != null)
        {
            await GmlPropertyWriter.StartObjectPropAsync<WniosekEGiB, OsobaDoKontaktu?>(w, p, ns, x => x.OsobaWyznaczonaDoKontaktu);
            await MessageBus.SendAsync(new OsobaDoKontaktuCommand(w, r.OsobaWyznaczonaDoKontaktu, s));
            await EndAsync(w);
        }

        await GmlPropertyWriter.WriteEnumListPropAsync<WniosekEGiB, WniosekEGiBPostacDokumentu>(w, p, ns, r, x => x.PostacDokumentow);

        await GmlPropertyWriter.WriteEnumListPropAsync<WniosekEGiB, WniosekEGiBSposobOdbioru>(w, p, ns, r, x => x.SposobyOdbioru);

        if (r.WysylkaNaAdresInny != null)
        {
            await GmlPropertyWriter.StartObjectPropAsync<WniosekEGiB, Adres?>(w, p, ns, x => x.WysylkaNaAdresInny);
            await MessageBus.SendAsync(new AdresCommand(w, r.WysylkaNaAdresInny, s));
            await EndAsync(w);
        }

        await GmlPropertyWriter.WriteStringPropIfNotNullAsync(w, p, ns, r, x => x.InnySposobOdbioru);
        await GmlPropertyWriter.WriteStringPropIfNotNullAsync(w, p, ns, r, x => x.DodatkoweWyjasnienia);

        await EndAsync(w);
    }
}
