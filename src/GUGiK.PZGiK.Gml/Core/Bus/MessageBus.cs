namespace GUGiK.PZGiK.Gml;

public class MessageBus : IMessageBus
{
    public async Task SendAsync<TRequest>(ICommand<TRequest> command)
    {
        if (command is null) throw new ArgumentNullException(nameof(command));

        var messageType = command.GetType();
        var handlerType = typeof(ICommandHandler<,>).MakeGenericType(
            messageType,
            new CommandInfo(messageType).ResultType);

        var resolved = ServiceLocator.Resolve(handlerType)
            ?? throw new InvalidOperationException($"Brak handlera dla {handlerType.FullName}.");

        dynamic handler = resolved;
        await handler.Handle((dynamic)command);
    }

    public async Task<TResponse> SendAsync<TResponse>(IQuery<TResponse> query)
    {
        if (query is null) throw new ArgumentNullException(nameof(query));

        var messageType = query.GetType();
        var handlerType = typeof(IQueryHandler<,>).MakeGenericType(
            messageType,
            new QueryInfo(messageType).ResultType);

        var resolved = ServiceLocator.Resolve(handlerType)
            ?? throw new InvalidOperationException($"Brak handlera dla {handlerType.FullName}.");

        dynamic handler = resolved;

        TResponse queryResponse = await handler.Handle((dynamic)query);

        return queryResponse;
    }

    public async Task<TValid> SendAsync<TValid>(IValidation<TValid> validation)
    {
        if (validation is null) throw new ArgumentNullException(nameof(validation));

        var messageType = validation.GetType();

        var handlerType = typeof(IValidationHandler<,>).MakeGenericType(
            messageType,
            new ValidationRequestInfo(messageType).ResultType);

        var resolved = ServiceLocator.Resolve(handlerType)
            ?? throw new InvalidOperationException($"Brak handlera dla {handlerType.FullName}.");

        dynamic handler = resolved;

        TValid response = await handler.Handle((dynamic)validation);

        return response;
    }
}
