using System.Xml;
namespace GUGiK.PZGiK.Gml;

public sealed class WniosekP4Command : ICommand<WniosekP4>
{
    public WniosekP4Command(XmlWriter xmlWriter, WniosekP4 request, WniosekSerializerSettings settings)
    {
        XmlWriter = xmlWriter ?? throw new ArgumentNullException(nameof(xmlWriter));
        Request = request ?? throw new ArgumentNullException(nameof(request));
        Settings = settings ?? throw new ArgumentNullException(nameof(settings));
    }

    public XmlWriter XmlWriter { get; }
    public WniosekP4 Request { get; }
    public WniosekSerializerSettings Settings { get; }
}
