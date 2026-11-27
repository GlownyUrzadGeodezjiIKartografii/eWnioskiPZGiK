namespace GUGiK.PZGiK.Gml;

public sealed class PropertyValid<T> : IPropertyValid
{
    public T? Value { get; set; } = default!;

    public MessageCodeValidation Validation { get; set; } = new();

    public bool IsNone() => Validation.IsNone();

    public bool IsFail() => Validation.IsFail();

    public bool IsPass() => Validation.IsPass();

    public bool IsWarning() => Validation.IsWarning();


    public void SetStatus()
    {
        if (Value is not ClassValid valid)
        {
            return;
        }

        valid.SetStatus();
        Validation.SetStatus(valid.Validation.Status);
    }

    public void Set(ValidationStatus status)
    {
        Validation.SetStatus(status);
    }
    public void Set(ValidationStatus status, string? message = null)
    {
        Validation.Set(status, message);
    }
    public void Set(ValidationStatus status, string message, CodeValidation code)
    {
        Validation.Set(status, message, code);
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

    public void SetNone()
    {
        Validation.SetNone();
    }

    public void SetPass()
    {
        Validation.SetPass();
    }
    public void SetPass(string? message = null)
    {
        Validation.SetPass(message);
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
}
