namespace GUGiK.PZGiK.Gml;

public interface IMessageBus
{
    Task SendAsync<TRequest>(ICommand<TRequest> command);
    Task<TResponse> SendAsync<TResponse>(IQuery<TResponse> query);
    Task<TValid> SendAsync<TValid>(IValidation<TValid> validation);
}
