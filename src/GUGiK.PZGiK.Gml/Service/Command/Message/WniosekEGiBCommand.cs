using System.Xml;
namespace GUGiK.PZGiK.Gml;

public sealed class WniosekEGiBCommand : ICommand<WniosekEGiB>
{
    public WniosekEGiBCommand(XmlWriter xmlWriter, WniosekEGiB request, WniosekSerializerSettings settings)
    {
        XmlWriter = xmlWriter ?? throw new ArgumentNullException(nameof(xmlWriter));
        Request = request ?? throw new ArgumentNullException(nameof(request));
        Settings = settings ?? throw new ArgumentNullException(nameof(settings));
    }

    public XmlWriter XmlWriter { get; }
    public WniosekEGiB Request { get; }
    public WniosekSerializerSettings Settings { get; }
}
