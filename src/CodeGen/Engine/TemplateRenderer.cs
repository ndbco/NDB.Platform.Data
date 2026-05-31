using HandlebarsDotNet;

namespace NDB.Platform.CodeGen.Engine;

/// <summary>Renders Handlebars templates using a token dictionary.</summary>
public static class TemplateRenderer
{
    /// <summary>Compiles and renders a Handlebars template with the given token dictionary.</summary>
    public static string Render(string template, Dictionary<string, string> tokens)
    {
        var compiled = Handlebars.Compile(template);
        return compiled(tokens);
    }
}
