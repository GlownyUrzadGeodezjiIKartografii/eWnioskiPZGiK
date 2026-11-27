using System.Xml;
namespace GUGiK.PZGiK.Gml;

public sealed class WniosekPCommand : ICommand<WniosekP>
{
    public WniosekPCommand(XmlWriter xmlWriter, WniosekP request, WniosekSerializerSettings settings)
    {
        XmlWriter = xmlWriter ?? throw new ArgumentNullException(nameof(xmlWriter));
        Request = request ?? throw new ArgumentNullException(nameof(request));
        Settings = settings ?? throw new ArgumentNullException(nameof(settings));
    }

    public XmlWriter XmlWriter { get; }
    public WniosekP Request { get; }
    public WniosekSerializerSettings Settings { get; }
}
