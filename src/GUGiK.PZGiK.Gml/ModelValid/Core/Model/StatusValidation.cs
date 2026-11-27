using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace GUGiK.PZGiK.Gml;

public class StatusValidation
{
    public ValidationStatus Status { get; set; } = ValidationStatus.None;

    public bool IsNone() => Status.IsNone();
    public bool IsFail() => Status.IsFail();
    public bool IsPass() => Status.IsPass();
    public bool IsWarning() => Status.IsWarning();

    public void SetStatus(ValidationStatus status)
    {
        Status = status;
    }
    public void SetFail() => SetStatus(ValidationStatus.Fail);
    public void SetNone() => SetStatus(ValidationStatus.None);
    public void SetPass() => SetStatus(ValidationStatus.Pass);
    public void SetWarning() => SetStatus(ValidationStatus.Warning);

    private static ValidationStatus CalculateStatus(object obj)
    {
        bool hasPass = false;

        foreach (var prop in obj.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public))
        {
            if (!prop.CanRead || prop.GetIndexParameters().Length != 0)
            {
                continue;
            }

            var value = prop.GetValue(obj);
            if (value is not IPropertyValid field)
            {
                continue;
            }

            if (field.IsFail())
            {
                return ValidationStatus.Fail;
            }

            if (field.IsPass())
            {
                hasPass = true;
            }
        }

        return hasPass
            ? ValidationStatus.Pass
            : ValidationStatus.Fail;
    }
    private static bool HasFail(object obj)
    {
        foreach (var prop in obj.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public))
        {
            if (!prop.CanRead || prop.GetIndexParameters().Length != 0)
            {
                continue;
            }

            var value = prop.GetValue(obj);
            if (value is null)
            {
                continue;
            }

            if (value is IPropertyValid field)
            {
                if (field.IsFail())
                {
                    return true;
                }
            }
        }

        return false;
    }

    public ValidationStatus GetStatus() => Status;
    public void SetStatus()
    {
        Status = CalculateStatus(this);
    }
}
