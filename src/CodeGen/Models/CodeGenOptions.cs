namespace NDB.Platform.CodeGen.Models;

/// <summary>Configuration options for code generation output.</summary>
public sealed class CodeGenOptions
{
    /// <summary>Root namespace of the consuming project. Default: <c>MyApp</c>.</summary>
    public string RootNamespace { get; set; } = "MyApp";

    /// <summary>Namespace of the scaffolded EF entity models. Default: <c>MyApp.Data.Model</c>.</summary>
    public string ModelNamespace { get; set; } = "MyApp.Data.Model";

    /// <summary>Base output directory for generated files. Default: <c>Generated</c>.</summary>
    public string OutputFolder { get; set; } = "Generated";
}
