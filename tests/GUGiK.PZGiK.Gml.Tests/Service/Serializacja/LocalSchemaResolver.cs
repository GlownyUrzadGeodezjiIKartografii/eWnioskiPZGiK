using System.Net;
using System.Reflection;
using System.Xml;

namespace GUGiK.PZGiK.Gml.Tests;

internal sealed class LocalSchemaResolver : XmlResolver
{
    private const string ResourcePrefix = "Schemas.External/";

    private readonly Assembly _assembly;
    private readonly Dictionary<string, string> _resources;

    public LocalSchemaResolver()
    {
        _assembly = typeof(LocalSchemaResolver).Assembly;

        _resources = _assembly.GetManifestResourceNames()
            .ToDictionary(
                name => name.Replace('\\', '/'),
                name => name,
                StringComparer.Ordinal);
    }

    public override ICredentials? Credentials
    {
        set { }
    }

    public override object GetEntity(
        Uri absoluteUri,
        string? role,
        Type? ofObjectToReturn)
    {
        if (!absoluteUri.IsAbsoluteUri ||
            (absoluteUri.Scheme != Uri.UriSchemeHttp &&
             absoluteUri.Scheme != Uri.UriSchemeHttps) ||
            !absoluteUri.IsDefaultPort ||
            absoluteUri.UserInfo.Length != 0 ||
            absoluteUri.Query.Length != 0 ||
            absoluteUri.Fragment.Length != 0)
        {
            throw new XmlException(
                $"Unsupported schema URI: {absoluteUri}");
        }

        if (ofObjectToReturn is not null &&
            ofObjectToReturn != typeof(Stream))
        {
            throw new XmlException(
                $"Unsupported resource type: {ofObjectToReturn}");
        }

        var resourceKey = ResourcePrefix +
            absoluteUri.Host + absoluteUri.AbsolutePath;

        if (!_resources.TryGetValue(resourceKey, out var resourceName))
        {
            throw new XmlException(
                $"Local schema not found: {absoluteUri}");
        }

        return _assembly.GetManifestResourceStream(resourceName)
            ?? throw new XmlException(
                $"Embedded schema not found: {resourceName}");
    }
}
