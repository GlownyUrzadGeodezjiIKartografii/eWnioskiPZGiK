using System.Xml;
namespace GUGiK.PZGiK.Gml;

public sealed class WniosekP6Command : ICommand<WniosekP6>
{
    public WniosekP6Command(XmlWriter xmlWriter, WniosekP6 request, WniosekSerializerSettings settings)
    {
        XmlWriter = xmlWriter ?? throw new ArgumentNullException(nameof(xmlWriter));
        Request = request ?? throw new ArgumentNullException(nameof(request));
        Settings = settings ?? throw new ArgumentNullException(nameof(settings));
    }

    public XmlWriter XmlWriter { get; }
    public WniosekP6 Request { get; }
    public WniosekSerializerSettings Settings { get; }
}
