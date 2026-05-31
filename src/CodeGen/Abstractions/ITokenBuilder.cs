using Microsoft.EntityFrameworkCore.Metadata;

namespace NDB.Platform.CodeGen.Abstractions;

/// <summary>Builds a token dictionary from <see cref="IEntityType"/> metadata for use in Handlebars template rendering.</summary>
public interface ITokenBuilder
{
    /// <summary>Builds the token dictionary for the given entity.</summary>
    Dictionary<string, string> Build(IEntityType entity, string contextNamespace, string modelNamespace);
}
