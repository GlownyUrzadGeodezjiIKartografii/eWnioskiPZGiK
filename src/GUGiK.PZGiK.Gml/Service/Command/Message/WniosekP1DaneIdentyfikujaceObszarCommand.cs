using System.Xml;
namespace GUGiK.PZGiK.Gml;

public sealed class WniosekP1DaneIdentyfikujaceObszarCommand : ICommand<WniosekP1DaneIdentyfikujaceObszar>
{
    public WniosekP1DaneIdentyfikujaceObszarCommand(XmlWriter xmlWriter, WniosekP1DaneIdentyfikujaceObszar request, WniosekSerializerSettings settings)
    {
        XmlWriter = xmlWriter ?? throw new ArgumentNullException(nameof(xmlWriter));
        Request = request ?? throw new ArgumentNullException(nameof(request));
        Settings = settings ?? throw new ArgumentNullException(nameof(settings));
    }

    public XmlWriter XmlWriter { get; }
    public WniosekP1DaneIdentyfikujaceObszar Request { get; }
    public WniosekSerializerSettings Settings { get; }
}
