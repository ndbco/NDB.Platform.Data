using NDB.Platform.CodeGen.Abstractions;
using NDB.Platform.CodeGen.Models;

namespace NDB.Platform.CodeGen.Implementations;

/// <summary>
/// Default set of CRUD templates — Command (Add/Edit/Delete), Query (GetById/GetList/GetPaged),
/// DTO objects (Request/Response/Contract), and Controller.
/// </summary>
public sealed class DefaultCrudTemplateProvider : ICrudTemplateProvider
{
    /// <inheritdoc/>
    public IEnumerable<CrudTemplate> GetTemplates() =>
    [
        new() { Name = "AddHandler",      Type = CrudType.Command,    TemplateFile = "AddHandler.hbs",      Folder = "Command",  FilePattern = "Add{{Entity}}Handler.cs" },
        new() { Name = "EditHandler",     Type = CrudType.Command,    TemplateFile = "EditHandler.hbs",     Folder = "Command",  FilePattern = "Edit{{Entity}}Handler.cs" },
        new() { Name = "DeleteHandler",   Type = CrudType.Command,    TemplateFile = "DeleteHandler.hbs",   Folder = "Command",  FilePattern = "Delete{{Entity}}Handler.cs" },
        new() { Name = "GetByIdHandler",  Type = CrudType.Query,      TemplateFile = "GetByIdHandler.hbs",  Folder = "Query",    FilePattern = "Get{{Entity}}ByIdHandler.cs" },
        new() { Name = "GetListHandler",  Type = CrudType.Query,      TemplateFile = "GetListHandler.hbs",  Folder = "Query",    FilePattern = "Get{{Entity}}ListHandler.cs" },
        new() { Name = "GetPagedHandler", Type = CrudType.Query,      TemplateFile = "GetPagedHandler.hbs", Folder = "Query",    FilePattern = "Get{{Entity}}PagedHandler.cs" },
        new() { Name = "Request",         Type = CrudType.Dto,        TemplateFile = "Request.hbs",         Folder = "Object",   FilePattern = "{{Entity}}Request.cs" },
        new() { Name = "Response",        Type = CrudType.Dto,        TemplateFile = "Response.hbs",        Folder = "Object",   FilePattern = "{{Entity}}Response.cs" },
        new() { Name = "Contract",        Type = CrudType.Dto,        TemplateFile = "Contract.hbs",        Folder = "Object",   FilePattern = "{{Entity}}Contract.cs" },
        new() { Name = "Controller",      Type = CrudType.Controller, TemplateFile = "Controller.hbs",      Folder = "API",      FilePattern = "{{Entity}}Controller.cs" },
    ];
}
