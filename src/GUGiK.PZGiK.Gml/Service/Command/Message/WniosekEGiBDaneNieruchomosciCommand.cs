using System.Xml;
namespace GUGiK.PZGiK.Gml;

public sealed class WniosekEGiBDaneNieruchomosciCommand : ICommand<WniosekEGiBDaneIdentyfikujaceNieruchomosc>
{
    public WniosekEGiBDaneNieruchomosciCommand(XmlWriter xmlWriter, WniosekEGiBDaneIdentyfikujaceNieruchomosc request, WniosekSerializerSettings settings)
    {
        XmlWriter = xmlWriter ?? throw new ArgumentNullException(nameof(xmlWriter));
        Request = request ?? throw new ArgumentNullException(nameof(request));
        Settings = settings ?? throw new ArgumentNullException(nameof(settings));
    }

    public XmlWriter XmlWriter { get; }
    public WniosekEGiBDaneIdentyfikujaceNieruchomosc Request { get; }
    public WniosekSerializerSettings Settings { get; }
}
