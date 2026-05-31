using Microsoft.EntityFrameworkCore.Metadata;
using NDB.Platform.CodeGen.Abstractions;
using NDB.Platform.CodeGen.Models;

namespace NDB.Platform.CodeGen.Engine;

/// <summary>Generates CRUD files for an entity using Handlebars templates.</summary>
public sealed class CrudTemplateEngine
{
    private readonly ICrudTemplateProvider _templates;
    private readonly ITemplateProvider _templateProvider;
    private readonly ITokenBuilder _tokenBuilder;
    private readonly IEntityRule _rule;

    /// <summary>Initializes a new instance of <see cref="CrudTemplateEngine"/>.</summary>
    /// <param name="templates">Provider for the list of CRUD templates to generate.</param>
    /// <param name="templateProvider">Provider for loading <c>.hbs</c> template content.</param>
    /// <param name="tokenBuilder">Builder for the per-entity token dictionary.</param>
    /// <param name="rule">Entity rules for view detection and field exclusion.</param>
    public CrudTemplateEngine(
        ICrudTemplateProvider templates,
        ITemplateProvider templateProvider,
        ITokenBuilder tokenBuilder,
        IEntityRule rule)
    {
        _templates = templates;
        _templateProvider = templateProvider;
        _tokenBuilder = tokenBuilder;
        _rule = rule;
    }

    /// <summary>Generates all CRUD files for the given entity into the output folder.</summary>
    /// <param name="entity">EF entity type metadata from the scaffolded DbContext model.</param>
    /// <param name="contextNs">DbContext namespace in the consuming project.</param>
    /// <param name="modelNs">Namespace model EF entities.</param>
    /// <param name="basePath">Base output directory. Generated files are written to <c>basePath/Generated/{EntityName}/{Folder}/</c>.</param>
    public void Generate(IEntityType entity, string contextNs, string modelNs, string basePath)
    {
        var tokens = _tokenBuilder.Build(entity, contextNs, modelNs);

        foreach (var tpl in _templates.GetTemplates())
        {
            // Skip command templates for view-mapped entities
            if (_rule.IsView(entity) && tpl.Type == CrudType.Command)
            {
                continue;
            }

            var template = _templateProvider.Load(tpl.TemplateFile);
            var content = TemplateRenderer.Render(template, tokens);
            var dir = Path.Combine(basePath, "Generated", entity.Name, tpl.Folder);
            Directory.CreateDirectory(dir);
            var file = tpl.FilePattern.Replace("{{Entity}}", entity.Name, StringComparison.Ordinal);
            File.WriteAllText(Path.Combine(dir, file), content);
        }
    }
}
