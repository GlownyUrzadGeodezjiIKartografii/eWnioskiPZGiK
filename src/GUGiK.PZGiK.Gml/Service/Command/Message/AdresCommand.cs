using System.Xml;
namespace GUGiK.PZGiK.Gml;

public sealed class AdresCommand : ICommand<Adres>
{
    public AdresCommand(XmlWriter xmlWriter, Adres request, WniosekSerializerSettings settings)
    {
        XmlWriter = xmlWriter ?? throw new ArgumentNullException(nameof(xmlWriter));
        Request = request ?? throw new ArgumentNullException(nameof(request));
        Settings = settings ?? throw new ArgumentNullException(nameof(settings));
    }

    public XmlWriter XmlWriter { get; }
    public Adres Request { get; }
    public WniosekSerializerSettings Settings { get; }
}
