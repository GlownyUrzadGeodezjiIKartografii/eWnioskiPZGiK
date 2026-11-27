namespace GUGiK.PZGiK.Gml;

internal sealed class CommandInfo
{
    public readonly Type CommandType;
    public readonly Type ResultType;

    public CommandInfo(Type commandType)
    {
        CommandType = commandType;
        ResultType = DetermineResultTypes(commandType).Single();
    }

    private static IEnumerable<Type> DetermineResultTypes(Type type)
    {
        return from interfaceType in type.GetInterfaces()
            where interfaceType.IsGenericType
            where interfaceType.GetGenericTypeDefinition() == typeof(ICommand<>)
            select interfaceType.GetGenericArguments()[0];
    }
}
