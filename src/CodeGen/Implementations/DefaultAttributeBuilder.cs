using System.Globalization;
using System.Text;
using Microsoft.EntityFrameworkCore.Metadata;
using NDB.Platform.CodeGen.Abstractions;

namespace NDB.Platform.CodeGen.Implementations;

/// <summary>Default attribute builder — generates C# property declarations with data annotations for codegen templates.</summary>
public sealed class DefaultAttributeBuilder : IAttributeBuilder
{
    private readonly IEntityRule _rule;

    /// <summary>Initializes a new instance of <see cref="DefaultAttributeBuilder"/>.</summary>
    /// <param name="rule">Entity rules for excluding audit fields and detecting views.</param>
    public DefaultAttributeBuilder(IEntityRule rule)
    {
        _rule = rule;
    }

    /// <inheritdoc/>
    public string BuildAdd(IEntityType entity)
    {
        var sb = new StringBuilder();
        foreach (var prop in entity.GetProperties().Where(p => !_rule.IsExcluded(p.Name)))
        {
            var typeName = ParseType(prop.ClrType);
            var nullable = prop.IsNullable ? "?" : "";
            if (!prop.IsNullable && prop.ClrType == typeof(string))
            {
                sb.AppendLine("    [Required]");
            }

            sb.AppendLine(CultureInfo.InvariantCulture, $"    public {typeName}{nullable} {prop.Name} {{ get; set; }}");
        }

        return sb.ToString().TrimEnd();
    }

    /// <inheritdoc/>
    public string BuildEdit(IEntityType entity) => BuildAdd(entity);

    /// <inheritdoc/>
    public string BuildRequest(IEntityType entity)
    {
        var sb = new StringBuilder();
        foreach (var prop in entity.GetProperties().Where(p => !_rule.IsExcluded(p.Name)))
        {
            var typeName = ParseType(prop.ClrType);
            var nullable = prop.IsNullable ? "?" : "";
            sb.AppendLine(CultureInfo.InvariantCulture, $"    public {typeName}{nullable} {prop.Name} {{ get; set; }}");
        }

        return sb.ToString().TrimEnd();
    }

    /// <inheritdoc/>
    public string BuildResponse(IEntityType entity)
    {
        var sb = new StringBuilder();
        foreach (var prop in entity.GetProperties())
        {
            var typeName = ParseType(prop.ClrType);
            var nullable = prop.IsNullable ? "?" : "";
            sb.AppendLine(CultureInfo.InvariantCulture, $"    public {typeName}{nullable} {prop.Name} {{ get; init; }}");
        }

        return sb.ToString().TrimEnd();
    }

    /// <inheritdoc/>
    public string BuildContract(IEntityType entity)
    {
        var sb = new StringBuilder();
        foreach (var prop in entity.GetProperties())
        {
            sb.AppendLine(CultureInfo.InvariantCulture, $"        \"{prop.Name}\",");
        }

        return sb.ToString().TrimEnd();
    }

    /// <inheritdoc/>
    public string BuildExport(IEntityType entity)
    {
        var sb = new StringBuilder();
        foreach (var prop in entity.GetProperties().Where(p => !_rule.IsExcluded(p.Name)))
        {
            var typeName = ParseType(prop.ClrType);
            var nullable = prop.IsNullable ? "?" : "";
            sb.AppendLine(CultureInfo.InvariantCulture, $"    public {typeName}{nullable} {prop.Name} {{ get; init; }}");
        }

        return sb.ToString().TrimEnd();
    }

    /// <inheritdoc/>
    public string ParseType(Type? clrType)
    {
        if (clrType is null)
        {
            return "object";
        }

        var underlying = Nullable.GetUnderlyingType(clrType) ?? clrType;

        return underlying.Name switch
        {
            nameof(Int32) => "int",
            nameof(Int64) => "long",
            nameof(Int16) => "short",
            nameof(Boolean) => "bool",
            nameof(Decimal) => "decimal",
            nameof(Double) => "double",
            nameof(Single) => "float",
            nameof(Byte) => "byte",
            nameof(String) => "string",
            nameof(Guid) => "Guid",
            nameof(DateTime) => "DateTime",
            nameof(DateTimeOffset) => "DateTimeOffset",
            nameof(DateOnly) => "DateOnly",
            nameof(TimeOnly) => "TimeOnly",
            _ => underlying.Name
        };
    }
}
