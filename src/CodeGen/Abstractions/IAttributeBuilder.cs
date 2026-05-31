using Microsoft.EntityFrameworkCore.Metadata;

namespace NDB.Platform.CodeGen.Abstractions;

/// <summary>Builds C# property declaration strings from <see cref="IEntityType"/> metadata for use as Handlebars template tokens.</summary>
public interface IAttributeBuilder
{
    /// <summary>Builds property declarations for an Add command, excluding the primary key and audit fields.</summary>
    string BuildAdd(IEntityType entity);

    /// <summary>Builds property declarations for an Edit command, excluding the primary key and audit fields.</summary>
    string BuildEdit(IEntityType entity);

    /// <summary>Builds property declarations for a request DTO.</summary>
    string BuildRequest(IEntityType entity);

    /// <summary>Builds property declarations for a response DTO. All fields are included as read-only init properties.</summary>
    string BuildResponse(IEntityType entity);

    /// <summary>Builds constant field name strings for a Contract class.</summary>
    string BuildContract(IEntityType entity);

    /// <summary>Builds property declarations for an export DTO.</summary>
    string BuildExport(IEntityType entity);

    /// <summary>Converts a CLR <see cref="Type"/> to its C# keyword equivalent (e.g. <c>System.Int32</c> → <c>int</c>).</summary>
    string ParseType(Type? clrType);
}
