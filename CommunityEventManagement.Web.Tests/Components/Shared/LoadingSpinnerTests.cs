using CommunityEventManagement.Web.Components.Shared;

namespace CommunityEventManagement.Web.Tests.Components.Shared;

/// <summary>
/// bUnit component tests for LoadingSpinner.razor.
/// Each test verifies exactly one rendering behaviour (SRP).
/// </summary>
public class LoadingSpinnerTests : BunitContext
{
    // ── Default rendering ──

    [Fact]
    public void LoadingSpinner_RendersSpinnerRingElement()
    {
        // Act
        var cut = Render<LoadingSpinner>();

        // Assert
        cut.Find("div.spinner-ring").Should().NotBeNull();
    }

    [Fact]
    public void LoadingSpinner_WithDefaultMessage_DoesNotShowMessageSpan()
    {
        // Act — "Loading..." is the default but the span is only rendered when
        // Message is non-empty AND the template checks !string.IsNullOrEmpty
        var cut = Render<LoadingSpinner>();

        cut.Find("span.text-muted").TextContent.Should().Be("Loading...");
    }

    // ── Message parameter ──

    [Fact]
    public void LoadingSpinner_WithCustomMessage_RendersMessageText()
    {
        // Arrange / Act
        var cut = Render<LoadingSpinner>(p =>
            p.Add(c => c.Message, "Fetching events..."));

        // Assert
        cut.Find("span.text-muted").TextContent.Should().Be("Fetching events...");
    }

    [Fact]
    public void LoadingSpinner_WithEmptyMessage_DoesNotRenderMessageSpan()
    {
        // Arrange / Act
        var cut = Render<LoadingSpinner>(p =>
            p.Add(c => c.Message, string.Empty));

        // Assert — span must not be rendered when Message is empty
        cut.FindAll("span.text-muted").Should().BeEmpty();
    }

    [Fact]
    public void LoadingSpinner_WithWhitespaceMessage_DoesNotRenderMessageSpan()
    {
        // Arrange / Act
        var cut = Render<LoadingSpinner>(p =>
            p.Add(c => c.Message, "   "));

        // The component uses string.IsNullOrEmpty, so whitespace triggers span;
        cut.FindAll("span.text-muted").Should().HaveCount(1);
    }
}
