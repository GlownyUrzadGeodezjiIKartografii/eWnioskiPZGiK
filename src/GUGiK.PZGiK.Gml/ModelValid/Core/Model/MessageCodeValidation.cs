using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GUGiK.PZGiK.Gml;

public class MessageCodeValidation : StatusValidation
{
    public string? Message { get; set; }
    public CodeValidation Code { get; set; } = CodeValidation.None;
    public string? ModelPath { get; set; }      
    public string? GmlAttribute { get; set; }

    public void Set(ValidationStatus status, string? message = null)
    {
        Message = message;
        SetStatus(status);
    }
    public void Set(ValidationStatus status, string message, CodeValidation code)
    {
        Message = message;
        Code = code;
        SetStatus(status);
    }

    public void SetFail(string message)
    {
        Message = message;
        SetFail();
    }
    public void SetFail(string message, CodeValidation code)
    {
        Message = message;
        Code = code;
        SetStatus(ValidationStatus.Fail);
    }
    public void SetPass(string? message = null) => Set(ValidationStatus.Pass, message);
    public void SetWarning(string message)
    {
        Message = message;
        SetWarning();
    }
    public void SetWarning(string message, CodeValidation code)
    {
        Message = message;
        Code = code;
        SetStatus(ValidationStatus.Warning);
    }
}
