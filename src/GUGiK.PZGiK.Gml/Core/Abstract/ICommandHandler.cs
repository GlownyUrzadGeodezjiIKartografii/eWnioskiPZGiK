namespace GUGiK.PZGiK.Gml;

public interface ICommandHandler<in TCommand, TRequest>
    where TCommand : ICommand<TRequest>
{
    Task Handle(TCommand command);
}
