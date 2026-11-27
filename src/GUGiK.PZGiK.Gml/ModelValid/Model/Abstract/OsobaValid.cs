using System.Text.Json.Serialization;

namespace GUGiK.PZGiK.Gml;

public abstract class OsobaValid : OsobaDoKontaktuValid
{
    public PropertyValid<string?> Pesel { get; set; } = new();
}
