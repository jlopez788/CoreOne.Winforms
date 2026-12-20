using CoreOne.Winforms.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace CoreOne.Winforms.Extensions;

public static class ServiceProviderExtensions
{
    public static IServiceCollection AddControlFactoriesFromTypeAssembly<T>(this IServiceCollection services) where T : class => RegisterWatchContextHandlers<T, IControlFactory>(services);

    public static IServiceCollection AddControlStylersFromTypeAssembly<T>(this IServiceCollection services) where T : class => RegisterWatchContextHandlers<T, IControlStyler>(services);

    public static IServiceCollection AddDropdownProvidersFromTypeAssembly<T>(this IServiceCollection services) where T : class
    {
        var assembly = typeof(T).Assembly;
        var providerType = typeof(IDropdownSourceProvider);
        var providerTypes = assembly.GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract && providerType.IsAssignableFrom(t))
            .ToList();

        providerTypes.Each(p => services.TryAddSingleton(p));
        return services;
    }

    public static IServiceCollection AddFormServices(this IServiceCollection services)
    {
        services
            .AddControlFactoriesFromTypeAssembly<IControlFactory>()
            .AddControlStylersFromTypeAssembly<IControlStyler>()
            .AddWatchHandlersFromTypeAssembly<IWatchFactory>()
            .AddSingleton<FormContainerHostService>()
            .AddSingleton<IPropertyGridItemFactory, PropertyGridItemFactory>()
            .AddSingleton<IGridLayoutManager, GridLayoutManager>()
            .AddSingleton<IModelBinder, ModelBinder>()
            .TryAddScoped<TargetCreator>();

        services.TryAddSingleton<ITheme>(_ => ThemePreset.Light.CreateTheme());
        services.TryAddSingleton<IThemeManager, ThemeManager>();

        return services;
    }

    public static IServiceCollection AddTheme(this IServiceCollection services, ITheme theme)
    {
        ArgumentNullException.ThrowIfNull(theme);
        services.Replace(ServiceDescriptor.Singleton<ITheme>(theme));
        services.TryAddSingleton<IThemeManager, ThemeManager>();
        return services;
    }

    public static IServiceCollection AddTheme(this IServiceCollection services, ThemePreset preset)
    {
        ArgumentNullException.ThrowIfNull(preset);
        return services.AddTheme(preset.CreateTheme());
    }

    public static IServiceCollection AddWatchHandlersFromTypeAssembly<T>(this IServiceCollection services) where T : class => RegisterWatchContextHandlers<T, IWatchFactory>(services);

    public static TargetCreator GetTargetCreator(this IServiceProvider? services)
    {
        var instance = services?.GetService(typeof(TargetCreator)) as TargetCreator;
        return instance ?? new TargetCreator(services);
    }

    private static IServiceCollection RegisterWatchContextHandlers<TAssembly, TFilter>(IServiceCollection services) where TAssembly : class
    {
        var assembly = typeof(TAssembly).Assembly;
        var handlerType = typeof(TFilter);
        var handlerTypes = assembly.GetTypes()
           .Where(t => t.IsClass && !t.IsAbstract && handlerType.IsAssignableFrom(t))
           .ToList();

        handlerTypes.Each(p => services.AddSingleton(handlerType, p));
        return services;
    }
}