using System.Xml;
namespace GUGiK.PZGiK.Gml;

public sealed class WniosekP2346DaneIdentyfikujaceObszarCommand : ICommand<WniosekP2346DaneIdentyfikujaceObszar>
{
    public WniosekP2346DaneIdentyfikujaceObszarCommand(XmlWriter xmlWriter, WniosekP2346DaneIdentyfikujaceObszar request, WniosekSerializerSettings settings)
    {
        XmlWriter = xmlWriter ?? throw new ArgumentNullException(nameof(xmlWriter));
        Request = request ?? throw new ArgumentNullException(nameof(request));
        Settings = settings ?? throw new ArgumentNullException(nameof(settings));
    }

    public XmlWriter XmlWriter { get; }
    public WniosekP2346DaneIdentyfikujaceObszar Request { get; }
    public WniosekSerializerSettings Settings { get; }
}
