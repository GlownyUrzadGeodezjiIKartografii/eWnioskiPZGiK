using System.Xml;
namespace GUGiK.PZGiK.Gml;

public sealed class AdresatWnioskuCommand : ICommand<AdresatWniosku>
{
    public AdresatWnioskuCommand(XmlWriter xmlWriter, AdresatWniosku request, WniosekSerializerSettings settings)
    {
        XmlWriter = xmlWriter ?? throw new ArgumentNullException(nameof(xmlWriter));
        Request = request ?? throw new ArgumentNullException(nameof(request));
        Settings = settings ?? throw new ArgumentNullException(nameof(settings));
    }

    public XmlWriter XmlWriter { get; }
    public AdresatWniosku Request { get; }
    public WniosekSerializerSettings Settings { get; }
}
