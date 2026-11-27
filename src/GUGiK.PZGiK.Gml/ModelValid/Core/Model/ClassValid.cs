using System.Reflection;
using System.Text.Json.Serialization;

namespace GUGiK.PZGiK.Gml;

public abstract class ClassValid
{
    public StatusValidation Validation { get; set; } = new();

    [JsonIgnore]
    public bool RequireAllPass { get; set; }

    public void RecalculateStatus()
    {
        var properties = GetType()
            .GetProperties(BindingFlags.Instance | BindingFlags.Public)
            .Where(x => x.CanRead && x.GetIndexParameters().Length == 0)
            .Where(x => x.Name != nameof(Validation))
            .Where(x => x.Name != nameof(RequireAllPass))
            .Select(x => x.GetValue(this))
            .OfType<IPropertyValid>()
            .ToList();

        foreach (var property in properties)
        {
            property.SetStatus();
        }

        Validation.SetStatus(GetStatus(
            properties.Select(x => x.Validation.Status),
            RequireAllPass));
    }
    public void SetStatus()
    {
        var statuses = GetType()
            .GetProperties(BindingFlags.Instance | BindingFlags.Public)
            .Where(x => x.CanRead && x.GetIndexParameters().Length == 0)
            .Where(x => x.Name != nameof(Validation))
            .Where(x => x.Name != nameof(RequireAllPass))
            .Select(x => x.GetValue(this))
            .OfType<IPropertyValid>()
            .Select(x => x.Validation.Status)
            .ToList();

        Validation.SetStatus(GetStatus(statuses, RequireAllPass));
    }

    public static ValidationStatus GetStatus(
        IEnumerable<ValidationStatus> statuses,
        bool requireAllPass = false)
    {
        var list = statuses.ToList();

        if (list.Any(x => x == ValidationStatus.Fail))
        {
            return ValidationStatus.Fail;
        }

        if (requireAllPass)
        {
            return list.Count > 0 && list.All(x => x == ValidationStatus.Pass)
                ? ValidationStatus.Pass
                : ValidationStatus.None;
        }

        if (list.Any(x => x == ValidationStatus.Pass))
        {
            return ValidationStatus.Pass;
        }

        return ValidationStatus.None;
    }
}
