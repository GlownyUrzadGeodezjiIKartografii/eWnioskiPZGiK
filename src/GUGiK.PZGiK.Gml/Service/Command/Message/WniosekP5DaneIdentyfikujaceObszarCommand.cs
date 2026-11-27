using System.Xml;
namespace GUGiK.PZGiK.Gml;

public sealed class WniosekP5DaneIdentyfikujaceObszarCommand : ICommand<WniosekP5DaneIdentyfikujaceObszar>
{
    public WniosekP5DaneIdentyfikujaceObszarCommand(XmlWriter xmlWriter, WniosekP5DaneIdentyfikujaceObszar request, WniosekSerializerSettings settings)
    {
        XmlWriter = xmlWriter ?? throw new ArgumentNullException(nameof(xmlWriter));
        Request = request ?? throw new ArgumentNullException(nameof(request));
        Settings = settings ?? throw new ArgumentNullException(nameof(settings));
    }

    public XmlWriter XmlWriter { get; }
    public WniosekP5DaneIdentyfikujaceObszar Request { get; }
    public WniosekSerializerSettings Settings { get; }
}
