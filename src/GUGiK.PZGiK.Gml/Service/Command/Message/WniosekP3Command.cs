using System.Xml;
namespace GUGiK.PZGiK.Gml;

public sealed class WniosekP3Command : ICommand<WniosekP3>
{
    public WniosekP3Command(XmlWriter xmlWriter, WniosekP3 request, WniosekSerializerSettings settings)
    {
        XmlWriter = xmlWriter ?? throw new ArgumentNullException(nameof(xmlWriter));
        Request = request ?? throw new ArgumentNullException(nameof(request));
        Settings = settings ?? throw new ArgumentNullException(nameof(settings));
    }

    public XmlWriter XmlWriter { get; }
    public WniosekP3 Request { get; }
    public WniosekSerializerSettings Settings { get; }
}
