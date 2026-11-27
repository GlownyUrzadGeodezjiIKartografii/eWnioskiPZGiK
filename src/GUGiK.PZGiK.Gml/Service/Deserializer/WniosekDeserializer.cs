using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
namespace GUGiK.PZGiK.Gml;

public sealed class WniosekDeserializer
{
    private static readonly UTF8Encoding StrictUtf8Encoding = new(false, true);
    private static readonly Regex XmlDeclarationRegex = new(
        @"^\uFEFF?\s*<\?xml\b[^>]*\?>",
        RegexOptions.Compiled | RegexOptions.CultureInvariant | RegexOptions.IgnoreCase);
    private static readonly Regex XmlDeclarationEncodingRegex = new(
        @"\bencoding\s*=\s*(?<quote>['""])(?<encoding>[^'""]+)\k<quote>",
        RegexOptions.Compiled | RegexOptions.CultureInvariant | RegexOptions.IgnoreCase);

    private readonly IMessageBus _bus;

    public WniosekDeserializer()
    {
        _bus = new MessageBus();
    }
    public WniosekDeserializer(IMessageBus bus)
    {
        _bus = bus ?? throw new ArgumentNullException(nameof(bus));
    }
           
    private Wniosek DeserializeFromXmlReader(XmlReader reader, bool preserveWhitespace)
    {
        var doc = new XmlDocument
        {
            PreserveWhitespace = preserveWhitespace
        };

        doc.Load(reader);

        var root = doc.DocumentElement;

        if (root == null)
        {
            throw new InvalidOperationException("Pusty dokument XML.");
        }

        if (root.LocalName != "Wniosek")
        {
            throw new InvalidOperationException("Brak elementu root: Wniosek.");
        }

        return _bus.SendAsync(new WniosekNodeQuery(root)).GetAwaiter().GetResult();
    }
    private static XmlReader CreateSafeReader(Stream stream, bool preserveWhitespace)
    {
        var settings = new XmlReaderSettings
        {
            DtdProcessing = DtdProcessing.Prohibit,
            IgnoreComments = true,
            IgnoreProcessingInstructions = true,
            IgnoreWhitespace = !preserveWhitespace,
            CloseInput = false
        };

        return XmlReader.Create(stream, settings);
    }
    private static XmlReader CreateSafeReader(TextReader reader, bool preserveWhitespace)
    {
        var settings = new XmlReaderSettings
        {
            DtdProcessing = DtdProcessing.Prohibit,
            IgnoreComments = true,
            IgnoreProcessingInstructions = true,
            IgnoreWhitespace = !preserveWhitespace,
            CloseInput = true
        };

        return XmlReader.Create(reader, settings);
    }

    public Wniosek DeserializeFromFile(string path, bool preserveWhitespace = false)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            throw new ArgumentNullException(nameof(path));
        }

        using (var fs = File.OpenRead(path))
        {
            return DeserializeFromStream(fs, preserveWhitespace);
        }
    }
    public Wniosek DeserializeFromStream(Stream stream, bool preserveWhitespace = false)
    {
        if (stream == null)
        {
            throw new ArgumentNullException(nameof(stream));
        }

        if (TryDeserializeUtf8PayloadWithInvalidUtf16Declaration(
            stream,
            preserveWhitespace,
            out var recovered))
        {
            return recovered;
        }

        using (var reader = CreateSafeReader(stream, preserveWhitespace))
        {
            return DeserializeFromXmlReader(reader, preserveWhitespace);
        }
    }
    public Wniosek DeserializeFromString(string xml, bool preserveWhitespace = false)
    {
        if (xml == null)
        {
            throw new ArgumentNullException(nameof(xml));
        }

        using (var sr = new StringReader(xml))
        using (var reader = CreateSafeReader(sr, preserveWhitespace))
        {
            return DeserializeFromXmlReader(reader, preserveWhitespace);
        }
    }
    public Task<Wniosek> DeserializeFromFileAsync(string path, bool preserveWhitespace = false)
    {
        return Task.FromResult(DeserializeFromFile(path, preserveWhitespace));
    }
    public Task<Wniosek> DeserializeFromStreamAsync(Stream stream, bool preserveWhitespace = false)
    {
        return Task.FromResult(DeserializeFromStream(stream, preserveWhitespace));
    }
    public Task<Wniosek> DeserializeFromStringAsync(string xml, bool preserveWhitespace = false)
    {
        return Task.FromResult(DeserializeFromString(xml, preserveWhitespace));
    }

    private bool TryDeserializeUtf8PayloadWithInvalidUtf16Declaration(
        Stream stream,
        bool preserveWhitespace,
        out Wniosek result)
    {
        result = null!;

        if (!stream.CanSeek)
        {
            return false;
        }

        var originalPosition = stream.Position;

        try
        {
            var bytes = ReadRemainingBytes(stream);

            if (!HasUtf16DeclarationWithoutUtf16Bom(bytes))
            {
                return false;
            }

            string xml;

            try
            {
                xml = StrictUtf8Encoding.GetString(bytes).TrimStart('\uFEFF');
            }
            catch (DecoderFallbackException)
            {
                return false;
            }

            xml = NormalizeXmlDeclarationEncodingToUtf8(xml);

            using var stringReader = new StringReader(xml);
            using var reader = CreateSafeReader(stringReader, preserveWhitespace);
            result = DeserializeFromXmlReader(reader, preserveWhitespace);
            return true;
        }
        finally
        {
            stream.Position = originalPosition;
        }
    }

    private static byte[] ReadRemainingBytes(Stream stream)
    {
        using var buffer = new MemoryStream();
        stream.CopyTo(buffer);
        return buffer.ToArray();
    }

    private static bool HasUtf16DeclarationWithoutUtf16Bom(byte[] bytes)
    {
        if (bytes.Length == 0 || HasUtf16Bom(bytes))
        {
            return false;
        }

        var previewOffset = HasUtf8Bom(bytes) ? 3 : 0;
        var previewLength = Math.Min(bytes.Length - previewOffset, 256);

        if (previewLength <= 0)
        {
            return false;
        }

        for (var i = previewOffset; i < previewOffset + Math.Min(previewLength, 64); i++)
        {
            if (bytes[i] == 0x00)
            {
                return false;
            }
        }

        var preview = Encoding.ASCII.GetString(bytes, previewOffset, previewLength);
        if (!TryGetXmlDeclarationEncoding(preview, out var declaredEncoding))
        {
            return false;
        }

        return declaredEncoding.Equals("utf-16", StringComparison.OrdinalIgnoreCase)
            || declaredEncoding.Equals("utf-16le", StringComparison.OrdinalIgnoreCase)
            || declaredEncoding.Equals("utf-16be", StringComparison.OrdinalIgnoreCase);
    }

    private static bool HasUtf8Bom(byte[] bytes)
    {
        return bytes.Length >= 3
            && bytes[0] == 0xEF
            && bytes[1] == 0xBB
            && bytes[2] == 0xBF;
    }

    private static bool HasUtf16Bom(byte[] bytes)
    {
        return bytes.Length >= 2
            && ((bytes[0] == 0xFF && bytes[1] == 0xFE)
                || (bytes[0] == 0xFE && bytes[1] == 0xFF));
    }

    private static string NormalizeXmlDeclarationEncodingToUtf8(string xml)
    {
        var declarationMatch = XmlDeclarationRegex.Match(xml);

        if (!declarationMatch.Success)
        {
            return xml;
        }

        var normalizedDeclaration = XmlDeclarationEncodingRegex.Replace(
            declarationMatch.Value,
            match => $"encoding={match.Groups["quote"].Value}utf-8{match.Groups["quote"].Value}",
            1);

        return string.Concat(
            xml.AsSpan(0, declarationMatch.Index),
            normalizedDeclaration,
            xml.AsSpan(declarationMatch.Index + declarationMatch.Length));
    }

    private static bool TryGetXmlDeclarationEncoding(string xmlPrefix, out string encoding)
    {
        encoding = string.Empty;

        var declarationMatch = XmlDeclarationRegex.Match(xmlPrefix);

        if (!declarationMatch.Success)
        {
            return false;
        }

        var encodingMatch = XmlDeclarationEncodingRegex.Match(declarationMatch.Value);

        if (!encodingMatch.Success)
        {
            return false;
        }

        encoding = encodingMatch.Groups["encoding"].Value;
        return true;
    }
}
