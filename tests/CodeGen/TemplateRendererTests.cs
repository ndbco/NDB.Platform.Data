using FluentAssertions;
using NDB.Platform.CodeGen.Engine;
using Xunit;

namespace NDB.Platform.Data.Tests.CodeGen;

public sealed class TemplateRendererTests
{
    [Fact]
    public void Render_BasicTemplate_ReturnsRenderedContent()
    {
        // Arrange
        var template = "Hello {{Name}}!";
        var tokens = new Dictionary<string, string> { ["Name"] = "World" };

        // Act
        var result = TemplateRenderer.Render(template, tokens);

        // Assert
        result.Should().Be("Hello World!");
    }

    [Fact]
    public void Render_MultipleTokens_ReplacesAll()
    {
        // Arrange
        var template = "namespace {{ns}}; public class {{Entity}}Handler {}";
        var tokens = new Dictionary<string, string>
        {
            ["ns"] = "MyApp.Core",
            ["Entity"] = "Product"
        };

        // Act
        var result = TemplateRenderer.Render(template, tokens);

        // Assert
        result.Should().Contain("namespace MyApp.Core;");
        result.Should().Contain("class ProductHandler");
    }

    [Fact]
    public void Render_MissingToken_LeavesBlankOrEmpty()
    {
        // Arrange
        var template = "public class {{Entity}}Handler : IHandler<{{MissingToken}}> {}";
        var tokens = new Dictionary<string, string> { ["Entity"] = "Order" };

        // Act
        var result = TemplateRenderer.Render(template, tokens);

        // Assert
        result.Should().Contain("OrderHandler");
        // Handlebars.Net renders missing tokens as empty string
        result.Should().NotContain("{{MissingToken}}");
    }

    [Fact]
    public void Render_FromActualTemplate_ProducesValidCsharp()
    {
        // Arrange
        var provider = new NDB.Platform.CodeGen.Implementations.EmbeddedTemplateProvider();
        var template = provider.Load("AddHandler.hbs");
        var tokens = new Dictionary<string, string>
        {
            ["ns"] = "MyApp",
            ["modelNs"] = "MyApp.Data.Model",
            ["Entity"] = "Customer",
            ["PkName"] = "Id",
            ["PkType"] = "int",
            ["AddAttributes"] = "    public string? Name { get; set; }",
            ["EditAttributes"] = "    public string? Name { get; set; }",
            ["RequestAttributes"] = "",
            ["ResponseAttributes"] = "",
            ["ContractAttributes"] = "",
            ["ExportAttributes"] = "",
            ["Block"] = "false",
            ["IsView"] = "false"
        };

        // Act
        var result = TemplateRenderer.Render(template, tokens);

        // Assert
        result.Should().Contain("Add" + "CustomerCommand");
        result.Should().Contain("namespace MyApp.Core.Customer.Command");
    }
}
