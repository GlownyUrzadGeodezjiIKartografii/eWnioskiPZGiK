using System.Xml;
namespace GUGiK.PZGiK.Gml;

public sealed class OsobaDoKontaktuCommand : ICommand<OsobaDoKontaktu>
{
    public OsobaDoKontaktuCommand(XmlWriter xmlWriter, OsobaDoKontaktu request, WniosekSerializerSettings settings)
    {
        XmlWriter = xmlWriter ?? throw new ArgumentNullException(nameof(xmlWriter));
        Request = request ?? throw new ArgumentNullException(nameof(request));
        Settings = settings ?? throw new ArgumentNullException(nameof(settings));
    }

    public XmlWriter XmlWriter { get; }
    public OsobaDoKontaktu Request { get; }
    public WniosekSerializerSettings Settings { get; }
}
