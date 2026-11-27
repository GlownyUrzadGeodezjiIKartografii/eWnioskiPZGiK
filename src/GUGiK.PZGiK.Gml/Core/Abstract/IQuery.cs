namespace GUGiK.PZGiK.Gml;

public interface IQuery
{
}

public interface IQuery<out TResponse> : IMessage, IQuery
{
}
