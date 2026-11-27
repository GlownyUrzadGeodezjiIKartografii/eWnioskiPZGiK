using System.Xml;
namespace GUGiK.PZGiK.Gml;

public sealed class WniosekP5Command : ICommand<WniosekP5>
{
    public WniosekP5Command(XmlWriter xmlWriter, WniosekP5 request, WniosekSerializerSettings settings)
    {
        XmlWriter = xmlWriter ?? throw new ArgumentNullException(nameof(xmlWriter));
        Request = request ?? throw new ArgumentNullException(nameof(request));
        Settings = settings ?? throw new ArgumentNullException(nameof(settings));
    }

    public XmlWriter XmlWriter { get; }
    public WniosekP5 Request { get; }
    public WniosekSerializerSettings Settings { get; }
}
