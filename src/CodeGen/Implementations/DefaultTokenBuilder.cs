using Microsoft.EntityFrameworkCore.Metadata;
using NDB.Platform.CodeGen.Abstractions;
using NDB.Platform.CodeGen.Utilities;

namespace NDB.Platform.CodeGen.Implementations;

/// <summary>Default token builder — builds a token dictionary from <see cref="IEntityType"/> metadata for Handlebars template rendering.</summary>
public sealed class DefaultTokenBuilder : ITokenBuilder
{
    private readonly IAttributeBuilder _attr;
    private readonly IEntityRule _rule;

    /// <summary>Initializes a new instance of <see cref="DefaultTokenBuilder"/>.</summary>
    /// <param name="attr">Attribute builder for generating property declarations.</param>
    /// <param name="rule">Entity rules for view detection and Active field presence.</param>
    public DefaultTokenBuilder(IAttributeBuilder attr, IEntityRule rule)
    {
        _attr = attr;
        _rule = rule;
    }

    /// <inheritdoc/>
    public Dictionary<string, string> Build(IEntityType entity, string contextNamespace, string modelNamespace)
    {
        var pk = entity.TryGetPrimaryKeyProperty();
        var ns = contextNamespace.Contains('.', StringComparison.Ordinal)
            ? contextNamespace[..contextNamespace.LastIndexOf('.')]
            : contextNamespace;

        return new Dictionary<string, string>
        {
            ["ns"] = ns,
            ["modelNs"] = modelNamespace,
            ["Entity"] = entity.Name,
            ["PkName"] = pk?.Name ?? "Id",
            ["PkType"] = _attr.ParseType(pk?.ClrType),
            ["AddAttributes"] = _attr.BuildAdd(entity),
            ["EditAttributes"] = _attr.BuildEdit(entity),
            ["RequestAttributes"] = _attr.BuildRequest(entity),
            ["ResponseAttributes"] = _attr.BuildResponse(entity),
            ["ContractAttributes"] = _attr.BuildContract(entity),
            ["ExportAttributes"] = _attr.BuildExport(entity),
            ["Block"] = _rule.HasActive(entity) ? "true" : "false",
            ["IsView"] = _rule.IsView(entity) ? "true" : "false"
        };
    }
}
