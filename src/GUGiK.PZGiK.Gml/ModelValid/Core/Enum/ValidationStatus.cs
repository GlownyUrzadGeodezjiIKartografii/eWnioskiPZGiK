using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GUGiK.PZGiK.Gml;

public enum ValidationStatus
{
    None = 0,
    Pass = 1,
    Fail = 2,
    Warning = 3,
}

public static class ValidationStatusExtension
{
    public static bool IsFail(this ValidationStatus status)
    {
        return status == ValidationStatus.Fail;
    }
    public static bool IsNone(this ValidationStatus status)
    {
        return status == ValidationStatus.None;
    }
    public static bool IsPass(this ValidationStatus status)
    {
        return status == ValidationStatus.Pass;
    }
    public static bool IsWarning(this ValidationStatus status)
    {
        return status == ValidationStatus.Warning;
    }
}
