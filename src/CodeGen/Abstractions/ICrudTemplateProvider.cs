using NDB.Platform.CodeGen.Models;

namespace NDB.Platform.CodeGen.Abstractions;

/// <summary>Provides the list of CRUD templates to generate.</summary>
public interface ICrudTemplateProvider
{
    /// <summary>Returns all templates that should be generated.</summary>
    IEnumerable<CrudTemplate> GetTemplates();
}
