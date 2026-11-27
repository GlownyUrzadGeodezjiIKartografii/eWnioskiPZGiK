using System.Xml;
namespace GUGiK.PZGiK.Gml
{
    public abstract class BaseSerializerCommandHandler : BaseCommandHandler
    {
        protected BaseSerializerCommandHandler(IMessageBus bus) : base(bus) { }

        protected static Task StartAsync(XmlWriter w, string prefix, string localName, string ns)   => w.WriteStartElementAsync(prefix, localName, ns);
        protected static Task EndAsync(XmlWriter w)   => w.WriteEndElementAsync();
    }
}
