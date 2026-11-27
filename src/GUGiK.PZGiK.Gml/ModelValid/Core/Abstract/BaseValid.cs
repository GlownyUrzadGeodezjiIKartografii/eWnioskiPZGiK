using System.Reflection;
using System.Text.Json.Serialization;

namespace GUGiK.PZGiK.Gml;

public abstract class BaseValid
{
    public StatusValidation Validation { get; set; } = new();

    [JsonIgnore]
    public bool RequireAllPass { get; set; }

    public void SetStatus()
    {
        var statuses = GetDirectStatuses().ToList();

        Validation.SetStatus(GetStatus(statuses, RequireAllPass));
    }

    protected IEnumerable<ValidationStatus> GetDirectStatuses()
    {
        foreach (var prop in GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public))
        {
            if (!prop.CanRead || prop.GetIndexParameters().Length != 0)
            {
                continue;
            }

            if (prop.Name == nameof(Validation) || prop.Name == nameof(RequireAllPass))
            {
                continue;
            }

            var value = prop.GetValue(this);

            if (value is IPropertyValid property)
            {
                property.SetStatus();
                yield return property.Validation.Status;
            }
        }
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

        return list.Any(x => x == ValidationStatus.Pass)
            ? ValidationStatus.Pass
            : ValidationStatus.None;
    }
}
