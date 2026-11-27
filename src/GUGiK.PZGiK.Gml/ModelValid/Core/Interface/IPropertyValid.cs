namespace GUGiK.PZGiK.Gml;

public interface IPropertyValid
{
    MessageCodeValidation Validation { get; }

    bool IsNone();
    bool IsFail();
    bool IsPass();

    void SetStatus();

    void SetNone();

    void SetPass();

    void SetPass(string message);

    void SetFail();

    void SetFail(string message);

    void SetFail(string message, CodeValidation code);

    void Set(ValidationStatus status);

    void Set(ValidationStatus status, string message);

    void Set(ValidationStatus status, string message, CodeValidation codek);
}
