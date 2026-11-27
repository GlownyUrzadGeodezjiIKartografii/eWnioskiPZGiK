using System.Linq.Expressions;
namespace GUGiK.PZGiK.Gml;

public sealed class OsobaDoKontaktuCommandHandler : BaseSerializerCommandHandler, ICommandHandler<OsobaDoKontaktuCommand, OsobaDoKontaktu>
{
    public OsobaDoKontaktuCommandHandler(IMessageBus bus) : base(bus)
    {
    }

    public async Task Handle(OsobaDoKontaktuCommand command)
    {
        var w = command.XmlWriter;
        var s = command.Settings;
        var r = command.Request;

        string p = s.PrefixWnp;
        string ns = WnpNamespace.Wnp;

        Task Str(Expression<Func<OsobaDoKontaktu, string?>> expr)
        {
            return GmlPropertyWriter.WriteStringPropIfNotNullAsync(w, p, ns, r, expr);
        }

        await GmlPropertyWriter.StartClassAsync<OsobaDoKontaktu>(w, p, ns)
            .ConfigureAwait(false);

        await Str(x => x.Imie)
            .ConfigureAwait(false);

        await Str(x => x.Nazwisko)
            .ConfigureAwait(false);

        await Str(x => x.Email)
            .ConfigureAwait(false);

        await Str(x => x.NrTelefonu)
            .ConfigureAwait(false);

        await EndAsync(w)
            .ConfigureAwait(false);
    }
}
