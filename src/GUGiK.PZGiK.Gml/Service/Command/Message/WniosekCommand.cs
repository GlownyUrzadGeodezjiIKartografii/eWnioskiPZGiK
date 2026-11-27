using System.Xml;
namespace GUGiK.PZGiK.Gml;

public sealed class WniosekCommand : ICommand<Wniosek>
{
    public WniosekCommand(XmlWriter xmlWriter, Wniosek request, WniosekSerializerSettings settings)
    {
        XmlWriter = xmlWriter ?? throw new ArgumentNullException(nameof(xmlWriter));
        Request = request ?? throw new ArgumentNullException(nameof(request));
        Settings = settings ?? throw new ArgumentNullException(nameof(settings));
    }

    public XmlWriter XmlWriter { get; }
    public Wniosek Request { get; }
    public WniosekSerializerSettings Settings { get; }
}
