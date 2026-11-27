namespace GUGiK.PZGiK.Gml;

public sealed class ValidationRequestInfo
{
    public readonly Type ValidationType;
    public readonly Type ResultType;

    public ValidationRequestInfo(Type validationType)
    {
        ValidationType = validationType;
        ResultType = DetermineResultTypes(validationType).Single();
    }

    private static IEnumerable<Type> DetermineResultTypes(Type type)
    {
        return from interfaceType in type.GetInterfaces()
               where interfaceType.IsGenericType
               where interfaceType.GetGenericTypeDefinition() == typeof(IValidation<>)
               select interfaceType.GetGenericArguments()[0];
    }
}
