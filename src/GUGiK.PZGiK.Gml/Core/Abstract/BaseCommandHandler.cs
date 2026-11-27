namespace GUGiK.PZGiK.Gml;

public abstract class BaseCommandHandler
{
    protected BaseCommandHandler()
        : this(new MessageBus())
    {
    }
    protected BaseCommandHandler(IMessageBus bus)
    {
        MessageBus = bus ?? throw new ArgumentNullException(nameof(bus));
    }

    protected readonly IMessageBus MessageBus;
}
