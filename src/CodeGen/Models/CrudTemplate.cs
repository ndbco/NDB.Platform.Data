namespace NDB.Platform.CodeGen.Models;

/// <summary>Metadata describing a single CRUD template.</summary>
public sealed class CrudTemplate
{
    /// <summary>Unique template name.</summary>
    public string Name { get; init; } = default!;

    /// <summary>Output type for this template.</summary>
    public CrudType Type { get; init; }

    /// <summary>Handlebars template file name, relative to the embedded resource path.</summary>
    public string TemplateFile { get; init; } = default!;

    /// <summary>Output subfolder within <c>Generated/{Entity}/</c>.</summary>
    public string Folder { get; init; } = default!;

    /// <summary>Output file name pattern. Use <c>{{Entity}}</c> as a placeholder for the entity name.</summary>
    public string FilePattern { get; init; } = default!;
}
