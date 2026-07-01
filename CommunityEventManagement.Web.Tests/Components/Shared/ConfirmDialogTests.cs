using CommunityEventManagement.Web.Components.Shared;
using Microsoft.AspNetCore.Components;

namespace CommunityEventManagement.Web.Tests.Components.Shared;

/// bUnit component tests for ConfirmDialog.razor.
/// Each test verifies exactly one rendering or interaction behaviour (SRP).
public class ConfirmDialogTests : BunitContext
{
    // ── Initial state ──

    [Fact]
    public void ConfirmDialog_IsNotVisible_RendersNothing_ByDefault()
    {
        // Act
        var cut = Render<ConfirmDialog>();

        // Assert — modal div should not be in the DOM before Show() is called
        cut.FindAll("div.modal").Should().BeEmpty();
    }

    // ── Show() ──

    [Fact]
    public async Task Show_RendersModalInDOM()
    {
        // Arrange
        var cut = Render<ConfirmDialog>();

        // Act
        await cut.InvokeAsync(() => cut.Instance.Show());
        cut.WaitForState(() => cut.FindAll("div.modal").Count == 1);

        // Assert
        cut.Find("div.modal").Should().NotBeNull();
    }

    [Fact]
    public async Task Show_RendersTitle_WhenTitleParameterProvided()
    {
        // Arrange
        var cut = Render<ConfirmDialog>(p =>
            p.Add(c => c.Title, "Delete Event"));

        // Act
        await cut.InvokeAsync(() => cut.Instance.Show());
        cut.WaitForState(() => cut.FindAll("div.modal").Count == 1);

        // Assert
        cut.Find("h5.modal-title").TextContent.Should().Contain("Delete Event");
    }

    [Fact]
    public async Task Show_RendersMessage_WhenMessageParameterProvided()
    {
        // Arrange
        const string msg = "Are you sure you want to delete this event?";
        var cut = Render<ConfirmDialog>(p =>
            p.Add(c => c.Message, msg));

        // Act
        await cut.InvokeAsync(() => cut.Instance.Show());
        cut.WaitForState(() => cut.FindAll("div.modal").Count == 1);

        // Assert
        cut.Find("p.text-secondary").TextContent.Should().Be(msg);
    }

    // ── Confirm button ───────────────────────────────────────────────────────

    [Fact]
    public async Task ConfirmButton_WhenClicked_InvokesOnConfirmedCallback()
    {
        // Arrange
        var callbackFired = false;
        var cut = Render<ConfirmDialog>(p =>
            p.Add(c => c.OnConfirmed, EventCallback.Factory.Create(this, () => callbackFired = true)));

        await cut.InvokeAsync(() => cut.Instance.Show());
        cut.WaitForState(() => cut.FindAll("div.modal").Count == 1);

        // Act — click the confirm button (contains "Confirm" text)
        var confirmBtn = cut.FindAll("button")
                            .First(b => b.TextContent.Contains("Confirm"));
        await cut.InvokeAsync(() => confirmBtn.Click());

        // Assert
        callbackFired.Should().BeTrue();
    }

    [Fact]
    public async Task ConfirmButton_WhenClicked_HidesTheModal()
    {
        // Arrange
        var cut = Render<ConfirmDialog>(p =>
            p.Add(c => c.OnConfirmed, EventCallback.Factory.Create(this, () => { })));

        await cut.InvokeAsync(() => cut.Instance.Show());
        cut.WaitForState(() => cut.FindAll("div.modal").Count == 1);

        // Act
        var confirmBtn = cut.FindAll("button")
                            .First(b => b.TextContent.Contains("Confirm"));
        await cut.InvokeAsync(() => confirmBtn.Click());

        // Assert
        cut.FindAll("div.modal").Should().BeEmpty();
    }

    // ── Cancel button ────────────────────────────────────────────────────────

    [Fact]
    public async Task CancelButton_WhenClicked_HidesTheModal()
    {
        // Arrange
        var cut = Render<ConfirmDialog>();
        await cut.InvokeAsync(() => cut.Instance.Show());
        cut.WaitForState(() => cut.FindAll("div.modal").Count == 1);

        // Act — click the Cancel button in the footer
        var cancelBtn = cut.FindAll("button")
                           .First(b => b.TextContent.Contains("Cancel"));
        await cut.InvokeAsync(() => cancelBtn.Click());

        // Assert
        cut.FindAll("div.modal").Should().BeEmpty();
    }

    [Fact]
    public async Task CancelButton_WhenClicked_InvokesOnCancelledCallback()
    {
        // Arrange
        var callbackFired = false;
        var cut = Render<ConfirmDialog>(p =>
            p.Add(c => c.OnCancelled, EventCallback.Factory.Create(this, () => callbackFired = true)));

        await cut.InvokeAsync(() => cut.Instance.Show());
        cut.WaitForState(() => cut.FindAll("div.modal").Count == 1);

        // Act
        var cancelBtn = cut.FindAll("button")
                           .First(b => b.TextContent.Contains("Cancel"));
        await cut.InvokeAsync(() => cancelBtn.Click());

        // Assert
        callbackFired.Should().BeTrue();
    }

    // ── Hide() ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task Hide_WhenCalledAfterShow_RemovesModalFromDOM()
    {
        // Arrange
        var cut = Render<ConfirmDialog>();
        await cut.InvokeAsync(() => cut.Instance.Show());
        cut.WaitForState(() => cut.FindAll("div.modal").Count == 1);

        // Act
        await cut.InvokeAsync(() => cut.Instance.Hide());
        cut.WaitForState(() => cut.FindAll("div.modal").Count == 0);

        // Assert
        cut.FindAll("div.modal").Should().BeEmpty();
    }
}
