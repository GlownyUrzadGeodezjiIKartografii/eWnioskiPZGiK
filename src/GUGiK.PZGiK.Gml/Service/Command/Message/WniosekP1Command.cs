using System.Xml;
namespace GUGiK.PZGiK.Gml;

public sealed class WniosekP1Command : ICommand<WniosekP1>
{
    public WniosekP1Command(XmlWriter xmlWriter, WniosekP1 request, WniosekSerializerSettings settings)
    {
        XmlWriter = xmlWriter ?? throw new ArgumentNullException(nameof(xmlWriter));
        Request = request ?? throw new ArgumentNullException(nameof(request));
        Settings = settings ?? throw new ArgumentNullException(nameof(settings));
    }

    public XmlWriter XmlWriter { get; }
    public WniosekP1 Request { get; }
    public WniosekSerializerSettings Settings { get; }
}
