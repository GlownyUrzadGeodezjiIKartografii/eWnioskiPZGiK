using System.Text;
using System.Xml;
namespace GUGiK.PZGiK.Gml;

public sealed class WniosekSerializer
{
    public WniosekSerializer(WniosekSerializerSettings? settings = null)
        : this(new MessageBus(), settings)
    {
    }
    public WniosekSerializer(IMessageBus bus, WniosekSerializerSettings? settings = null)
    {
        _bus = bus ?? throw new ArgumentNullException(nameof(bus));
        _settings = settings ?? new WniosekSerializerSettings();
        NormalizeSettings();
    }

    private readonly IMessageBus _bus;
    private readonly WniosekSerializerSettings _settings;

    private void NormalizeSettings()
    {
        if (!string.IsNullOrWhiteSpace(_settings.PrefixWnp) &&
            _settings.Namespaces.ContainsKey(_settings.PrefixWnp) == false)
        {
            _settings.Namespaces[_settings.PrefixWnp] = WnpNamespace.Wnp;
        }

        if (!string.IsNullOrWhiteSpace(_settings.PrefixGml) &&
            _settings.Namespaces.ContainsKey(_settings.PrefixGml) == false)
        {
            _settings.Namespaces[_settings.PrefixGml] = WnpNamespace.Gml;
        }
    }

    private XmlWriter CreateWriter(TextWriter tw) => XmlWriter.Create(tw, CreateXmlWriterSettings());
    private XmlWriter CreateWriter(Stream stream) => XmlWriter.Create(stream, CreateXmlWriterSettings());
    private XmlWriterSettings CreateXmlWriterSettings()
    {
        return new XmlWriterSettings
        {
            Encoding = _settings.Encoding ?? Encoding.UTF8,
            Indent = _settings.Indent,
            OmitXmlDeclaration = _settings.OmitXmlDeclaration,
            CloseOutput = _settings.CloseOutput,

            Async = true,

            NewLineHandling = NewLineHandling.Entitize
        };
    }

    private Task SerializeInternalAsync(XmlWriter w, Wniosek wniosek)
    {
        return _bus.SendAsync(new WniosekCommand(w, wniosek, _settings));
    }

    public string SerializeToString(Wniosek wniosek)
        => SerializeToStringAsync(wniosek).GetAwaiter().GetResult();
    public void SerializeToFile(string path, Wniosek wniosek)
        => SerializeToFileAsync(path, wniosek).GetAwaiter().GetResult();
    public void SerializeToStream(Stream stream, Wniosek wniosek)
        => SerializeToStreamAsync(stream, wniosek).GetAwaiter().GetResult();

    public async Task<string> SerializeToStringAsync(Wniosek wniosek)
    {
        if (wniosek is null) throw new ArgumentNullException(nameof(wniosek));

        using var sw = new EncodingStringWriter(_settings.Encoding ?? Encoding.UTF8);
        using var xw = CreateWriter(sw);

        await SerializeInternalAsync(xw, wniosek).ConfigureAwait(false);
        await xw.FlushAsync().ConfigureAwait(false);

        return sw.ToString();
    }
    public async Task SerializeToFileAsync(string path, Wniosek wniosek)
    {
        if (string.IsNullOrWhiteSpace(path)) throw new ArgumentNullException(nameof(path));
        if (wniosek is null) throw new ArgumentNullException(nameof(wniosek));

        using var fs = new FileStream(
            path,
            FileMode.Create,
            FileAccess.Write,
            FileShare.None,
            bufferSize: 64 * 1024,
            useAsync: true);

        await SerializeToStreamAsync(fs, wniosek).ConfigureAwait(false);
    }
    public async Task SerializeToStreamAsync(Stream stream, Wniosek wniosek)
    {
        if (stream is null) throw new ArgumentNullException(nameof(stream));
        if (wniosek is null) throw new ArgumentNullException(nameof(wniosek));

        using var xw = CreateWriter(stream);

        await SerializeInternalAsync(xw, wniosek).ConfigureAwait(false);
        await xw.FlushAsync().ConfigureAwait(false);
    }

    private sealed class EncodingStringWriter(Encoding encoding) : StringWriter
    {
        public override Encoding Encoding { get; } = encoding;
    }
}
