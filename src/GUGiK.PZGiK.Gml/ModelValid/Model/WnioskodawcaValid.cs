using System.Text.Json.Serialization;

namespace GUGiK.PZGiK.Gml;

public sealed class WnioskodawcaValid : OsobaValid
{
    public PropertyValid<string?> Nazwa { get; set; } = new();
    public PropertyValid<string?> Regon { get; set; } = new();
    public PropertyValid<RodzajWnioskodawcy?> RodzajWnioskodawcy { get; set; } = new();
    public PropertyValid<AdresValid?> Adres { get; set; } = new();

    [JsonIgnore]
    public bool CzyWlascicielLubWladajacy { get; set;  }
    [JsonIgnore]
    public bool WymagajImieNazwiskoIPesel => CzyWlascicielLubWladajacy && RodzajWnioskodawcy.Value == Gml.RodzajWnioskodawcy.OsobaFizyczna;
    [JsonIgnore]
    public bool WymagajNazweIRegon => CzyWlascicielLubWladajacy && RodzajWnioskodawcy.Value == Gml.RodzajWnioskodawcy.OsobaPrawna;
}
