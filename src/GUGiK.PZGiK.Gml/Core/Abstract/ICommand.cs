namespace GUGiK.PZGiK.Gml;

public interface ICommand
{
}

public interface ICommand<TRequest> : IMessage, ICommand
{
}
