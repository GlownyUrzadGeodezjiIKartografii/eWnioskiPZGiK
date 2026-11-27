namespace GUGiK.PZGiK.Gml;

internal sealed class QueryInfo
{
    public readonly Type QueryType;
    public readonly Type ResultType;

    public QueryInfo(Type queryType)
    {
        QueryType = queryType;
        ResultType = DetermineResultTypes(queryType).Single();
    }

    private static IEnumerable<Type> DetermineResultTypes(Type type)
    {
        return from interfaceType in type.GetInterfaces()
            where interfaceType.IsGenericType
            where interfaceType.GetGenericTypeDefinition() == typeof(IQuery<>)
            select interfaceType.GetGenericArguments()[0];
    }
}
