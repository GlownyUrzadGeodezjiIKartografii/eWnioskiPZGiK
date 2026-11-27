using System.Collections;
using System.Reflection;

namespace GUGiK.PZGiK.Gml.Tests;

public static class ValidationStatusReader
{
    public static List<ValidationStatusNode> GetStatuses(
        ClassValid valid,
        string path)
    {
        var result = new List<ValidationStatusNode>();

        ReadClass(valid, path, result);

        return result;
    }

    private static void ReadClass(
        ClassValid valid,
        string path,
        List<ValidationStatusNode> result)
    {
        result.Add(new ValidationStatusNode(
            path + ".Validation",
            valid.Validation.Status));

        foreach (var propertyInfo in valid.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public))
        {
            if (!propertyInfo.CanRead || propertyInfo.GetIndexParameters().Length != 0)
            {
                continue;
            }

            if (propertyInfo.Name == nameof(ClassValid.Validation) ||
                propertyInfo.Name == nameof(ClassValid.RequireAllPass))
            {
                continue;
            }

            var value = propertyInfo.GetValue(valid);

            if (value is not IPropertyValid propertyValid)
            {
                continue;
            }

            var propertyPath = path + "." + propertyInfo.Name;

            result.Add(new ValidationStatusNode(
                propertyPath + ".Validation",
                propertyValid.Validation.Status));

            ReadPropertyValue(value, propertyPath, result);
        }
    }

    private static void ReadPropertyValue(
        object propertyValid,
        string path,
        List<ValidationStatusNode> result)
    {
        var valueProperty = propertyValid.GetType().GetProperty("Value");

        if (valueProperty is null)
        {
            return;
        }

        var value = valueProperty.GetValue(propertyValid);

        if (value is ClassValid classValid)
        {
            ReadClass(classValid, path + ".Value", result);

            return;
        }

        if (value is IEnumerable enumerable && value is not string)
        {
            var index = 0;

            foreach (var item in enumerable)
            {
                if (item is IPropertyValid itemValid)
                {
                    var itemPath = path + ".Value[" + index + "]";

                    result.Add(new ValidationStatusNode(
                        itemPath + ".Validation",
                        itemValid.Validation.Status));

                    ReadPropertyValue(item, itemPath, result);
                }

                index++;
            }
        }
    }
}

public sealed class ValidationStatusNode
{
    public ValidationStatusNode(
        string path,
        ValidationStatus status)
    {
        Path = path;
        Status = status;
    }

    public string Path { get; }

    public ValidationStatus Status { get; }
}
