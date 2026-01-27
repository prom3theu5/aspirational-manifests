namespace Aspirate.Cli.Middleware;

internal static class DependencyInjectionMiddleware
{
    private static IServiceProvider? _serviceProvider;

    public static RootCommand ConfigureServices(this RootCommand rootCommand, Action<ServiceCollection> configureServices)
    {
        var services = new ServiceCollection();
        configureServices(services);
        _serviceProvider = services.BuildServiceProvider();
        return rootCommand;
    }

    public static T GetService<T>() where T : notnull
    {
        return _serviceProvider.GetRequiredService<T>()
            ?? throw new InvalidOperationException("Service provider not configured");
    }
}
