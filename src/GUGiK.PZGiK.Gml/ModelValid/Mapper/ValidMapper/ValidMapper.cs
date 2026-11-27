using System.Reflection;

namespace GUGiK.PZGiK.Gml;

public static class ValidMapper
{
    public static void MapProperty<T>(
        PropertyValid<T> field,
        T value,
        Type modelType,
        string modelPropertyName,
        string modelPath)
    {
        ArgumentNullException.ThrowIfNull(field);
        ArgumentNullException.ThrowIfNull(modelType);
        ArgumentNullException.ThrowIfNullOrEmpty(modelPropertyName);
        ArgumentNullException.ThrowIfNullOrEmpty(modelPath);

        PropertyInfo? property = GetModelProperty(modelType, modelPropertyName);

        field.Value = value;
        field.Validation.ModelPath = modelPath;
        field.Validation.GmlAttribute = property.GetGmlName();
    }

    public static void MapListProperty<T>(
        ListPropertyValid<T> field,
        List<T> list,
        Type modelType,
        string modelPropertyName,
        string modelPath)
    {
        ArgumentNullException.ThrowIfNull(field);
        ArgumentNullException.ThrowIfNull(list);
        ArgumentNullException.ThrowIfNull(modelType);
        ArgumentNullException.ThrowIfNullOrEmpty(modelPropertyName);
        ArgumentNullException.ThrowIfNullOrEmpty(modelPath);

        PropertyInfo? property = GetModelProperty(modelType, modelPropertyName);
        string gmlAttribute = property.GetGmlName();

        field.Value.Clear();
        field.Validation.ModelPath = modelPath;
        field.Validation.GmlAttribute = gmlAttribute;

        for (int i = 0; i < list.Count; i++)
        {
            field.Value.Add(new PropertyValid<T>
            {
                Value = list[i],
                Validation =
                {
                    ModelPath = modelPath + "[" + i + "]",
                    GmlAttribute = gmlAttribute
                }
            });
        }
    }

    public static void MapListProperty<TModel, TValid>(
        ListPropertyValid<TValid> field,
        List<TModel> list,
        Func<TModel, string, TValid> mapper,
        Type modelType,
        string modelPropertyName,
        string modelPath)
    {
        ArgumentNullException.ThrowIfNull(field);
        ArgumentNullException.ThrowIfNull(list);
        ArgumentNullException.ThrowIfNull(mapper);
        ArgumentNullException.ThrowIfNull(modelType);
        ArgumentNullException.ThrowIfNullOrEmpty(modelPropertyName);
        ArgumentNullException.ThrowIfNullOrEmpty(modelPath);

        PropertyInfo? property = GetModelProperty(modelType, modelPropertyName);
        string gmlAttribute = property.GetGmlName();

        field.Value.Clear();
        field.Validation.ModelPath = modelPath;
        field.Validation.GmlAttribute = gmlAttribute;

        for (int i = 0; i < list.Count; i++)
        {
            string itemPath = modelPath + "[" + i + "]";
            TValid value = mapper(list[i], itemPath);

            field.Value.Add(new PropertyValid<TValid>
            {
                Value = value,
                Validation =
                {
                    ModelPath = itemPath,
                    GmlAttribute = gmlAttribute
                }
            });
        }
    }

    public static List<T> ToList<T>(this ListPropertyValid<T> field)
    {
        ArgumentNullException.ThrowIfNull(field);

        List<T> result = [];

        foreach (PropertyValid<T> item in field.Value)
        {
            if (item.Value is null)
            {
                continue;
            }

            result.Add(item.Value);
        }

        return result;
    }

    public static List<TModel> ToList<TValid, TModel>(
        this ListPropertyValid<TValid> field,
        Func<TValid, TModel> mapper)
    {
        ArgumentNullException.ThrowIfNull(field);
        ArgumentNullException.ThrowIfNull(mapper);

        List<TModel> result = [];

        foreach (PropertyValid<TValid> item in field.Value)
        {
            if (item.Value is null)
            {
                continue;
            }

            TModel model = mapper(item.Value);

            if (model is null)
            {
                continue;
            }

            result.Add(model);
        }

        return result;
    }

    private static PropertyInfo GetModelProperty(
        Type modelType,
        string modelPropertyName)
    {
        Type? currentType = modelType;

        while (currentType is not null)
        {
            PropertyInfo? property = currentType.GetProperty(
                modelPropertyName,
                BindingFlags.Instance |
                BindingFlags.Public |
                BindingFlags.DeclaredOnly);

            if (property is not null)
            {
                return property;
            }

            currentType = currentType.BaseType;
        }

        throw new InvalidOperationException(
            "Nie znaleziono właściwości modelu: "
            + modelType.FullName
            + "."
            + modelPropertyName);
    }
}
