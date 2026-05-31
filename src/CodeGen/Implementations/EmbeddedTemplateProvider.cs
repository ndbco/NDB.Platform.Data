using System.Reflection;
using NDB.Platform.CodeGen.Abstractions;

namespace NDB.Platform.CodeGen.Implementations;

/// <summary>Loads Handlebars templates from embedded resources in the given assembly.</summary>
public sealed class EmbeddedTemplateProvider : ITemplateProvider
{
    private readonly Assembly _assembly;

    /// <summary>Initializes a new instance of <see cref="EmbeddedTemplateProvider"/>.</summary>
    /// <param name="assembly">Assembly to load embedded resources from. Defaults to the <c>NDB.Platform.Data</c> assembly.</param>
    public EmbeddedTemplateProvider(Assembly? assembly = null)
        => _assembly = assembly ?? Assembly.GetExecutingAssembly();

    /// <inheritdoc/>
    public string Load(string templateName)
    {
        var resourceNames = _assembly.GetManifestResourceNames();
        var res = resourceNames
            .FirstOrDefault(n => n.EndsWith(templateName, StringComparison.OrdinalIgnoreCase))
            ?? throw new InvalidOperationException(
                $"Embedded template '{templateName}' was not found. " +
                $"Available resources: {string.Join(", ", resourceNames)}");

        using var stream = _assembly.GetManifestResourceStream(res)!;
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}
