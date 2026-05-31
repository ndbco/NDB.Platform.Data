using Microsoft.Extensions.DependencyInjection;
using NDB.Platform.CodeGen.Abstractions;
using NDB.Platform.CodeGen.Engine;
using NDB.Platform.CodeGen.Implementations;

namespace NDB.Platform.CodeGen;

/// <summary>Extension methods for registering CodeGen services.</summary>
public static class DependencyInjection
{
    /// <summary>Registers all CodeGen services: entity rules, attribute builder, token builder, template provider, template list, and the engine.</summary>
    public static IServiceCollection AddNdbCodeGen(this IServiceCollection services)
    {
        services.AddSingleton<IEntityRule, DefaultEntityRule>();
        services.AddSingleton<IAttributeBuilder, DefaultAttributeBuilder>();
        services.AddSingleton<ITokenBuilder, DefaultTokenBuilder>();
        services.AddSingleton<ITemplateProvider, EmbeddedTemplateProvider>();
        services.AddSingleton<ICrudTemplateProvider, DefaultCrudTemplateProvider>();
        services.AddSingleton<CrudTemplateEngine>();
        return services;
    }
}
