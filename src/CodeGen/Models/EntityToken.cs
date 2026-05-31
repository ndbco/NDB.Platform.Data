namespace NDB.Platform.CodeGen.Models;

/// <summary>Token values for a single entity used during Handlebars template rendering.</summary>
public sealed class EntityToken
{
    /// <summary>Entity class name.</summary>
    public string EntityName { get; init; } = default!;

    /// <summary>Primary key property name.</summary>
    public string PrimaryKeyName { get; init; } = default!;

    /// <summary>C# type of the primary key (e.g. <c>int</c>, <c>long</c>, <c>Guid</c>, <c>string</c>).</summary>
    public string PrimaryKeyType { get; init; } = default!;

    /// <summary>Output namespace for generated files.</summary>
    public string Namespace { get; init; } = default!;

    /// <summary>Namespace of the EF entity models.</summary>
    public string ModelNamespace { get; init; } = default!;
}
