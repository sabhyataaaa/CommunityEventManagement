using CommunityEventManagement.Web.Components.Shared;

namespace CommunityEventManagement.Web.Tests.Components.Shared;

/// bUnit component tests for AlertMessage.razor.
/// Each test verifies exactly one rendering or interaction behaviour (SRP).
public class AlertMessageTests : BunitContext
{
    // ── Initial state ─

    [Fact]
    public void AlertMessage_IsNotVisible_RendersNothing_ByDefault()
    {
        var cut = Render<AlertMessage>();

        cut.FindAll("div.alert").Should().BeEmpty();
    }

    // ── Show() method ─

    [Fact]
    public async Task Show_WithSuccessType_RendersAlertWithSuccessClass()
    {
        var cut = Render<AlertMessage>();

        await cut.InvokeAsync(() => cut.Instance.Show("Operation completed!", "success"));
        cut.WaitForState(() => cut.FindAll("div.alert-success").Count == 1);

        cut.Find("div.alert-success").Should().NotBeNull();
    }

    [Fact]
    public async Task Show_WithDangerType_RendersAlertWithDangerClass()
    {
        var cut = Render<AlertMessage>();

        await cut.InvokeAsync(() => cut.Instance.Show("Something went wrong.", "danger"));
        cut.WaitForState(() => cut.FindAll("div.alert-danger").Count == 1);

        cut.Find("div.alert-danger").Should().NotBeNull();
    }

    [Fact]
    public async Task Show_WithMessage_RendersMessageText()
    {
        var cut = Render<AlertMessage>();
        const string expectedMessage = "Event registered successfully!";

        await cut.InvokeAsync(() => cut.Instance.Show(expectedMessage, "success"));
        cut.WaitForState(() => cut.FindAll("div.alert").Count == 1);

        cut.Markup.Should().Contain(expectedMessage);
    }

    [Fact]
    public async Task Show_WithInfoType_RendersInfoIconClass()
    {
        var cut = Render<AlertMessage>();

        await cut.InvokeAsync(() => cut.Instance.Show("Heads up!", "info"));
        cut.WaitForState(() => cut.FindAll("div.alert").Count == 1);

        // info icon is bi-info-circle-fill
        cut.Find("i.bi-info-circle-fill").Should().NotBeNull();
    }

    [Fact]
    public async Task Show_WithSuccessType_RendersSuccessIconClass()
    {
        var cut = Render<AlertMessage>();

        await cut.InvokeAsync(() => cut.Instance.Show("Saved!", "success"));
        cut.WaitForState(() => cut.FindAll("div.alert").Count == 1);

        // success icon is bi-check-circle-fill
        cut.Find("i.bi-check-circle-fill").Should().NotBeNull();
    }

    [Fact]
    public async Task Show_WithDangerType_RendersWarningIconClass()
    {
        var cut = Render<AlertMessage>();

        await cut.InvokeAsync(() => cut.Instance.Show("Error!", "danger"));
        cut.WaitForState(() => cut.FindAll("div.alert").Count == 1);

        // danger icon is bi-exclamation-triangle-fill
        cut.Find("i.bi-exclamation-triangle-fill").Should().NotBeNull();
    }

    // ── Dismiss button ──

    [Fact]
    public async Task DismissButton_WhenClicked_HidesTheAlert()
    {
        var cut = Render<AlertMessage>();
        await cut.InvokeAsync(() => cut.Instance.Show("Dismiss me", "info"));
        cut.WaitForState(() => cut.FindAll("div.alert").Count == 1);

        cut.Find("button.btn-close").Click();

        cut.FindAll("div.alert").Should().BeEmpty();
    }
}
