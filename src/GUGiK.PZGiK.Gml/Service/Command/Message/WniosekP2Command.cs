using System.Xml;
namespace GUGiK.PZGiK.Gml;

public sealed class WniosekP2Command : ICommand<WniosekP2>
{
    public WniosekP2Command(XmlWriter xmlWriter, WniosekP2 request, WniosekSerializerSettings settings)
    {
        XmlWriter = xmlWriter ?? throw new ArgumentNullException(nameof(xmlWriter));
        Request = request ?? throw new ArgumentNullException(nameof(request));
        Settings = settings ?? throw new ArgumentNullException(nameof(settings));
    }

    public XmlWriter XmlWriter { get; }
    public WniosekP2 Request { get; }
    public WniosekSerializerSettings Settings { get; }
}
