using System.Reflection;
using FluentAssertions;

namespace GUGiK.PZGiK.Gml.Tests;

public static class ValidationStatusAssert
{
    public static void ShouldHaveStatus(
        StatusValidation validation,
        ValidationStatus expectedStatus,
        string path)
    {
        validation.Should().NotBeNull(path);
        validation.Status.Should().Be(expectedStatus, path);
    }

    public static void ShouldBePass(
        StatusValidation validation,
        string path)
    {
        ShouldHaveStatus(validation, ValidationStatus.Pass, path);
    }

    public static void ShouldBeFail(
        StatusValidation validation,
        string path)
    {
        ShouldHaveStatus(validation, ValidationStatus.Fail, path);
    }

    public static void ShouldBeNone(
        StatusValidation validation,
        string path)
    {
        ShouldHaveStatus(validation, ValidationStatus.None, path);
    }

    public static void ShouldHavePropertyStatus(
        IPropertyValid property,
        ValidationStatus expectedStatus,
        string path)
    {
        property.Should().NotBeNull(path);
        property.Validation.Should().NotBeNull(path);
        property.Validation.Status.Should().Be(expectedStatus, path);
    }

    public static void ShouldHaveClassStatus(
        ClassValid valid,
        ValidationStatus expectedStatus,
        string path)
    {
        valid.Should().NotBeNull(path);
        valid.Validation.Should().NotBeNull(path);
        valid.Validation.Status.Should().Be(expectedStatus, path);
    }

    public static void ShouldHaveAllDirectPropertiesStatus(
        ClassValid valid,
        ValidationStatus expectedStatus,
        string path)
    {
        foreach (var property in GetDirectProperties(valid))
        {
            property.Validation.Status.Should().Be(
                expectedStatus,
                $"{path}.{property.GetType().Name}");
        }
    }

    public static void ShouldHaveNoDirectFail(
        ClassValid valid,
        string path)
    {
        foreach (var property in GetDirectProperties(valid))
        {
            property.Validation.Status.Should().NotBe(
                ValidationStatus.Fail,
                path);
        }
    }

    public static void ShouldHaveAtLeastOneDirectPass(
        ClassValid valid,
        string path)
    {
        GetDirectProperties(valid)
            .Any(x => x.Validation.Status == ValidationStatus.Pass)
            .Should()
            .BeTrue(path);
    }

    public static void ShouldHaveNoFailDeep(
        ClassValid valid,
        string path)
    {
        var failures = GetAllStatuses(valid, path)
            .Where(x => x.Status == ValidationStatus.Fail)
            .ToList();

        failures.Should().BeEmpty(
            "Nie powinno być błędów walidacji. Błędy: {0}",
            string.Join(", ", failures.Select(x => x.Path)));
    }

    public static void ShouldHaveAnyFailDeep(
        ClassValid valid,
        string path)
    {
        GetAllStatuses(valid, path)
            .Any(x => x.Status == ValidationStatus.Fail)
            .Should()
            .BeTrue(path);
    }

    public static void ShouldHaveAllRequiredPassDeep(
        ClassValid valid,
        string path)
    {
        var invalid = GetAllStatuses(valid, path)
            .Where(x => x.Status == ValidationStatus.Fail)
            .ToList();

        invalid.Should().BeEmpty(
            "Nie powinno być statusów Fail. Błędy: {0}",
            string.Join(", ", invalid.Select(x => x.Path)));
    }

    public static void ShouldHaveStatusDeep(
        ClassValid valid,
        string expectedPath,
        ValidationStatus expectedStatus)
    {
        var status = GetAllStatuses(valid, valid.GetType().Name)
            .FirstOrDefault(x => x.Path == expectedPath);

        status.Should().NotBeNull($"Nie znaleziono ścieżki: {expectedPath}");
        status!.Status.Should().Be(expectedStatus, expectedPath);
    }

    public static void ShouldHaveListStatus<T>(
        ListPropertyValid<T> list,
        ValidationStatus expectedStatus,
        string path)
    {
        list.Should().NotBeNull(path);
        list.Validation.Status.Should().Be(expectedStatus, path);
    }

    public static void ShouldHaveAllListItemsStatus<T>(
        ListPropertyValid<T> list,
        ValidationStatus expectedStatus,
        string path)
    {
        list.Should().NotBeNull(path);

        for (var i = 0; i < list.Value.Count; i++)
        {
            list.Value[i].Validation.Status.Should().Be(
                expectedStatus,
                $"{path}[{i}]");
        }
    }

    public static void ShouldHaveListItemStatus<T>(
        ListPropertyValid<T> list,
        int index,
        ValidationStatus expectedStatus,
        string path)
    {
        list.Should().NotBeNull(path);
        list.Value.Count.Should().BeGreaterThan(index, path);

        list.Value[index].Validation.Status.Should().Be(
            expectedStatus,
            $"{path}[{index}]");
    }

    public static void ShouldHaveNestedClassStatus<T>(
        PropertyValid<T> property,
        ValidationStatus expectedStatus,
        string path)
    {
        property.Should().NotBeNull(path);
        property.Value.Should().NotBeNull(path);

        property.Value.Should().BeAssignableTo<ClassValid>(path);

        var valid = (ClassValid)(object)property.Value!;
        valid.Validation.Status.Should().Be(expectedStatus, path);
    }

    public static void ShouldHaveNestedListClassesStatus<T>(
        ListPropertyValid<T> list,
        ValidationStatus expectedStatus,
        string path)
    {
        list.Should().NotBeNull(path);

        for (var i = 0; i < list.Value.Count; i++)
        {
            var item = list.Value[i];

            if (item.Value is not ClassValid valid)
            {
                continue;
            }

            valid.Validation.Status.Should().Be(
                expectedStatus,
                $"{path}[{i}].Value.Validation");
        }
    }

    public static void ShouldMatchCalculatedClassStatus(
        ClassValid valid,
        string path)
    {
        var statuses = GetDirectProperties(valid)
            .Select(x => x.Validation.Status)
            .ToList();

        var expectedStatus = ClassValid.GetStatus(statuses, valid.RequireAllPass);

        valid.Validation.Status.Should().Be(expectedStatus, path);
    }

    public static void ShouldMatchCalculatedListStatus<T>(
        ListPropertyValid<T> list,
        string path)
    {
        var statuses = list.Value
            .Select(x => x.Validation.Status)
            .ToList();

        var expectedStatus = ClassValid.GetStatus(statuses, list.RequireAllPass);

        list.Validation.Status.Should().Be(expectedStatus, path);
    }

    public static void ShouldHaveValidModelPathsDeep(
        ClassValid valid,
        string path)
    {
        var missingPaths = GetAllPropertyValidations(valid, path)
            .Where(x => x.Validation.Status != ValidationStatus.None)
            .Where(x => string.IsNullOrWhiteSpace(x.Validation.ModelPath))
            .Select(x => x.Path)
            .ToList();

        missingPaths.Should().BeEmpty(
            "Pola ze statusem Pass/Fail powinny mieć ModelPath. Braki: {0}",
            string.Join(", ", missingPaths));
    }

    public static void ShouldHaveValidGmlAttributesDeep(
        ClassValid valid,
        string path)
    {
        var missingAttributes = GetAllPropertyValidations(valid, path)
            .Where(x => x.Validation.Status != ValidationStatus.None)
            .Where(x => string.IsNullOrWhiteSpace(x.Validation.GmlAttribute))
            .Select(x => x.Path)
            .ToList();

        missingAttributes.Should().BeEmpty(
            "Pola ze statusem Pass/Fail powinny mieć GmlAttribute. Braki: {0}",
            string.Join(", ", missingAttributes));
    }

    public static void ShouldPrintStatusesDeep(
        ClassValid valid,
        string path)
    {
        foreach (var item in GetAllStatuses(valid, path))
        {
            TestContext.Out.WriteLine($"{item.Path}: {item.Status}");
        }
    }

    private static IEnumerable<IPropertyValid> GetDirectProperties(
        ClassValid valid)
    {
        return valid.GetType()
            .GetProperties(BindingFlags.Instance | BindingFlags.Public)
            .Where(x => x.CanRead && x.GetIndexParameters().Length == 0)
            .Where(x => x.Name != nameof(ClassValid.Validation))
            .Where(x => x.Name != nameof(ClassValid.RequireAllPass))
            .Select(x => x.GetValue(valid))
            .OfType<IPropertyValid>();
    }

    private static IEnumerable<ValidationStatusInfo> GetAllStatuses(
        ClassValid valid,
        string path)
    {
        yield return new ValidationStatusInfo(
            path + ".Validation",
            valid.Validation.Status);

        foreach (var item in GetAllPropertyValidations(valid, path))
        {
            yield return new ValidationStatusInfo(
                item.Path + ".Validation",
                item.Validation.Status);
        }
    }

    private static IEnumerable<PropertyValidationInfo> GetAllPropertyValidations(
        ClassValid valid,
        string path)
    {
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

            yield return new PropertyValidationInfo(
                propertyPath,
                propertyValid.Validation);

            foreach (var nested in GetNestedPropertyValidations(value, propertyPath))
            {
                yield return nested;
            }
        }
    }

    private static IEnumerable<PropertyValidationInfo> GetNestedPropertyValidations(
        object value,
        string path)
    {
        var valueProperty = value.GetType().GetProperty("Value");

        if (valueProperty is null)
        {
            yield break;
        }

        var innerValue = valueProperty.GetValue(value);

        if (innerValue is ClassValid classValid)
        {
            foreach (var nested in GetAllPropertyValidations(classValid, path + ".Value"))
            {
                yield return nested;
            }

            yield break;
        }

        if (innerValue is System.Collections.IEnumerable enumerable && innerValue is not string)
        {
            var index = 0;

            foreach (var item in enumerable)
            {
                if (item is IPropertyValid propertyValid)
                {
                    var itemPath = path + ".Value[" + index + "]";

                    yield return new PropertyValidationInfo(
                        itemPath,
                        propertyValid.Validation);

                    foreach (var nested in GetNestedPropertyValidations(item, itemPath))
                    {
                        yield return nested;
                    }
                }

                index++;
            }
        }
    }

    private sealed class ValidationStatusInfo
    {
        public ValidationStatusInfo(
            string path,
            ValidationStatus status)
        {
            Path = path;
            Status = status;
        }

        public string Path { get; }

        public ValidationStatus Status { get; }
    }

    private sealed class PropertyValidationInfo
    {
        public PropertyValidationInfo(
            string path,
            MessageCodeValidation validation)
        {
            Path = path;
            Validation = validation;
        }

        public string Path { get; }

        public MessageCodeValidation Validation { get; }
    }
}
