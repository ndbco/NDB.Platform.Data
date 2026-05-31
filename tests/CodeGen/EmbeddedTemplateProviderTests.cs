using FluentAssertions;
using NDB.Platform.CodeGen.Implementations;
using Xunit;

namespace NDB.Platform.Data.Tests.CodeGen;

public sealed class EmbeddedTemplateProviderTests
{
    [Fact]
    public void Load_ExistingTemplate_ReturnsContent()
    {
        // Arrange
        var provider = new EmbeddedTemplateProvider();

        // Act
        var content = provider.Load("AddHandler.hbs");

        // Assert
        content.Should().NotBeNullOrEmpty();
        content.Should().Contain("{{Entity}}");
    }

    [Fact]
    public void Load_UnknownTemplate_ThrowsInvalidOperationException()
    {
        // Arrange
        var provider = new EmbeddedTemplateProvider();

        // Act
        var act = () => provider.Load("NonExistent.hbs");

        // Assert
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*NonExistent.hbs*");
    }

    [Fact]
    public void Load_CaseInsensitiveMatch_ReturnsContent()
    {
        // Arrange
        var provider = new EmbeddedTemplateProvider();

        // Act
        var content = provider.Load("addhandler.hbs"); // lowercase

        // Assert
        content.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public void Load_ControllerTemplate_ReturnsControllerContent()
    {
        // Arrange
        var provider = new EmbeddedTemplateProvider();

        // Act
        var content = provider.Load("Controller.hbs");

        // Assert
        content.Should().Contain("{{Entity}}Controller");
        content.Should().Contain("[ApiController]");
    }
}
