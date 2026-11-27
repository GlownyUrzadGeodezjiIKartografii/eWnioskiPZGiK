using Autofac;
namespace GUGiK.PZGiK.Gml;

internal sealed class ServiceLocator
{
    private static readonly Lazy<ServiceLocator> _instance = new(() => new ServiceLocator());
    private readonly IContainer _container;

    private ServiceLocator()
    {
        var builder = new ContainerBuilder();

        builder.RegisterType<MessageBus>()
            .As<IMessageBus>()
            .SingleInstance();

        builder.RegisterAssemblyTypes(AppDomain.CurrentDomain.GetAssemblies())
               .AsClosedTypesOf(typeof(ICommandHandler<,>))
               .InstancePerLifetimeScope();

        builder.RegisterAssemblyTypes(AppDomain.CurrentDomain.GetAssemblies())
               .AsClosedTypesOf(typeof(IQueryHandler<,>))
               .InstancePerLifetimeScope();

        builder.RegisterAssemblyTypes(AppDomain.CurrentDomain.GetAssemblies())
            .AsClosedTypesOf(typeof(IValidationHandler<,>))
            .InstancePerLifetimeScope();

        _container = builder.Build();
    }

    private static ServiceLocator Instance => _instance.Value;

    public static object? Resolve(Type serviceType)
    {
        return Instance._container.TryResolve(serviceType, out var service)
            ? service
            : null;
    }
    public static TService? Resolve<TService>()
        where TService : class
    {
        return Instance._container.TryResolve<TService>(out var service)
            ? service
            : null;
    }
}
