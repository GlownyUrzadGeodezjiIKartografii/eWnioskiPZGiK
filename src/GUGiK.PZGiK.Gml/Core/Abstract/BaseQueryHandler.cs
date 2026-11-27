namespace GUGiK.PZGiK.Gml;

public abstract class BaseQueryHandler
{
    protected readonly IMessageBus MessageBus;

    protected BaseQueryHandler()
    {
        MessageBus = new MessageBus();
    }
}
