namespace NDB.Platform.CodeGen.Models;

/// <summary>Specifies the kind of CRUD output to generate.</summary>
public enum CrudType
{
    /// <summary>Command handlers — Add, Edit, Delete.</summary>
    Command,

    /// <summary>Query handlers — GetById, GetList, GetPaged.</summary>
    Query,

    /// <summary>DTO classes — Request, Response, Contract.</summary>
    Dto,

    /// <summary>REST API controller scaffold.</summary>
    Controller
}
