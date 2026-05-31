namespace NDB.Platform.CodeGen.Abstractions;

/// <summary>Loads Handlebars template content from an embedded resource or the file system.</summary>
public interface ITemplateProvider
{
    /// <summary>Loads a template by name. Throws <see cref="InvalidOperationException"/> if the template is not found.</summary>
    string Load(string templateName);
}
