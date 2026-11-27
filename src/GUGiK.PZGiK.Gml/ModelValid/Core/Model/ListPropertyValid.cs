using System.Text.Json.Serialization;

namespace GUGiK.PZGiK.Gml;

public sealed class ListPropertyValid<T> : IPropertyValid
{
    public List<PropertyValid<T>> Value { get; set; } = [];

    public MessageCodeValidation Validation { get; set; } = new();

    [JsonIgnore]
    public bool RequireAllPass { get; set; }

    public bool IsNone() => Validation.IsNone();

    public bool IsFail() => Validation.IsFail();

    public bool IsPass() => Validation.IsPass();

    public bool IsWarning() => Validation.IsWarning();

    public void SetStatus()
    {
        foreach (var item in Value)
        {
            item.SetStatus();
        }

        var statuses = Value
            .Select(x => x.Validation.Status)
            .ToList();

        Validation.SetStatus(ClassValid.GetStatus(statuses, RequireAllPass));
    }

    public void SetNone()
    {
        Validation.SetNone();
    }

    public void SetPass()
    {
        Validation.SetPass();
    }
    public void SetPass(string message)
    {
        Validation.SetPass(message);
    }

    public void SetFail()
    {
        Validation.SetFail();
    }
    public void SetFail(string message)
    {
        Validation.SetFail(message);
    }
    public void SetFail(string message, CodeValidation code)
    {
        Validation.SetFail(message, code);
    }

    public void SetWarning()
    {
        Validation.SetWarning();
    }
    public void SetWarning(string message)
    {
        Validation.SetWarning(message);
    }
    public void SetWarning(string message, CodeValidation code)
    {
        Validation.SetWarning(message, code);
    }

    public void Set(ValidationStatus status)
    {
        Validation.SetStatus(status);
    }
    public void Set(ValidationStatus status, string message)
    {
        Validation.Set(status, message);
    }
    public void Set(ValidationStatus status, string message, CodeValidation code)
    {
        Validation.Set(status, message, code);
    }

    public void SetPassForItems()
    {
        foreach (var item in Value)
        {
            item.SetPass();
        }

        SetStatus();
    }
    public void SetPassForItems(string message)
    {
        foreach (var item in Value)
        {
            item.SetPass(message);
        }

        SetStatus();
    }
}
