using System;

namespace SlowMauiApp.Helpers;

public static class ServiceHelper
{
    private static IServiceProvider CustomServiceProvider;

    /// <summary>
    /// Gets the required service of specified type.
    /// </summary>
    /// <typeparam name="TService">The type of the service to get.</typeparam>
    /// <returns>The service of the specified type.</returns>
    public static TService GetRequiredService<TService>() where TService : class
    {
        return ServiceProvider.GetRequiredService<TService>();
    }

    /// <summary>
    /// Gets the all the services that implement the provided type.
    /// </summary>
    /// <typeparam name="TService">The type of the services to get.</typeparam>
    /// <returns>A list of registered services that implement the specified type.</returns>
    public static IEnumerable<TService> GetRequiredServices<TService>() where TService : class
    {
        return ServiceProvider.GetServices<TService>();
    }

    /// <summary>
    /// Gets the required service of the specified type from the provided parameter.
    /// </summary>
    /// <param name="type">The type of the service to get.</param>
    /// <returns>The service of the specified type.</returns>
    public static object GetRequiredService(Type type)
    {
        return ServiceProvider.GetRequiredService(type);
    }

    /// <summary>
    /// Get or sets the Services based on which platform it is being requested.
    /// </summary>
    /// <exception cref="NotSupportedException">Thrown if requested from an unsupported platform.</exception>
    public static IServiceProvider ServiceProvider
    {
        get
        {
            // If a custom service provider was provided, return it. The main use case
            // for this is to be overriden by unit tests that don't have a platform service
            // collection.
            if (CustomServiceProvider != null)
            {
                return CustomServiceProvider;
            }

            if (IPlatformApplication.Current == null)
            {
                throw new NotSupportedException("Platform application unexpectedly null");
            }

            return IPlatformApplication.Current.Services;
        }
    }

    /// <summary>
    /// Override the service provider. The main use case for this is by unit tests.
    /// </summary>
    /// <param name="serviceProvider">The service provider.</param>
    internal static void OverrideServiceProvider(IServiceProvider serviceProvider)
    {
        CustomServiceProvider = serviceProvider;
    }
}
