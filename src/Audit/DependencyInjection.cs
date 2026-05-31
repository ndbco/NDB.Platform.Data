using Mediator;
using Microsoft.Extensions.DependencyInjection;
using NDB.Platform.Audit.Behaviors;
using NDB.Platform.Audit.Internal;

namespace NDB.Platform.Audit;

/// <summary>Extension methods for registering audit services.</summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registers <see cref="IAuditContext"/>, <see cref="IAuditService"/>, and optionally the <see cref="Behaviors.AuditActorBehavior{TMessage,TResponse}"/> Mediator pipeline behavior.
    /// </summary>
    public static IServiceCollection AddNdbAudit(
        this IServiceCollection services,
        Action<AuditOptions>? configure = null)
    {
        var options = new AuditOptions();
        configure?.Invoke(options);

        services.AddSingleton<IAuditContext, AuditContext>();
        services.AddScoped<IAuditService, DefaultAuditService>();

        if (options.EnableActorBehavior)
        {
            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(AuditActorBehavior<,>));
        }

        return services;
    }
}
