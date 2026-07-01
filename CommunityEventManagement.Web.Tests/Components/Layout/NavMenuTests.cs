using CommunityEventManagement.Web.Components.Layout;
using Microsoft.AspNetCore.Components;

namespace CommunityEventManagement.Web.Tests.Components.Layout;

/// <summary>
/// bUnit component tests for NavMenu.razor.
/// Uses bUnit's built-in FakeAuthorizationService / FakeAuthenticationStateProvider
/// (accessed via ctx.AddTestAuthorization()) to simulate different login states
/// without a real Identity / cookie provider.
///
/// Each test verifies exactly one role-based or interaction behaviour (SRP).
/// </summary>
public class NavMenuTests : BunitContext
{
    // ── Guest (unauthenticated) ──

    [Fact]
    public void NavMenu_WhenUnauthenticated_RendersLoginLink()
    {
        // Arrange — no authorization context = unauthenticated
        this.AddAuthorization();

        // Act
        var cut = Render<NavMenu>();

        // Assert
        cut.FindAll("a[href='/login']").Should().HaveCountGreaterThan(0);
    }

    [Fact]
    public void NavMenu_WhenUnauthenticated_RendersRegisterLink()
    {
        // Arrange
        this.AddAuthorization();

        // Act
        var cut = Render<NavMenu>();

        // Assert
        cut.FindAll("a[href='/register']").Should().HaveCountGreaterThan(0);
    }

    [Fact]
    public void NavMenu_WhenUnauthenticated_DoesNotRenderLogoutLink()
    {
        // Arrange
        this.AddAuthorization();

        // Act
        var cut = Render<NavMenu>();

        // Assert — logout link should only appear when authenticated
        cut.FindAll("a[href='/account/logout']").Should().BeEmpty();
    }

    [Fact]
    public void NavMenu_WhenUnauthenticated_DoesNotRenderAdminDropdown()
    {
        // Arrange
        this.AddAuthorization();

        // Act
        var cut = Render<NavMenu>();

        // Assert — no Admin dropdown for guests
        cut.FindAll("a[href='/admin/dashboard']").Should().BeEmpty();
    }

    // ── Authenticated participant (User role) ──

    [Fact]
    public void NavMenu_WhenAuthenticatedAsUser_RendersLogoutLink()
    {
        // Arrange
        var authCtx = this.AddAuthorization();
        authCtx.SetAuthorized("alice@example.com");
        authCtx.SetRoles("Participant");

        // Act
        var cut = Render<NavMenu>();

        // Assert
        cut.FindAll("a[href='/account/logout']").Should().HaveCountGreaterThan(0);
    }

    [Fact]
    public void NavMenu_WhenAuthenticatedAsUser_RendersMyEventsLink()
    {
        // Arrange
        var authCtx = this.AddAuthorization();
        authCtx.SetAuthorized("alice@example.com");
        authCtx.SetRoles("Participant");

        // Act
        var cut = Render<NavMenu>();

        // Assert
        cut.FindAll("a[href='/my-events']").Should().HaveCountGreaterThan(0);
    }

    [Fact]
    public void NavMenu_WhenAuthenticatedAsUser_DoesNotRenderLoginLink()
    {
        // Arrange
        var authCtx = this.AddAuthorization();
        authCtx.SetAuthorized("alice@example.com");
        authCtx.SetRoles("Participant");

        // Act
        var cut = Render<NavMenu>();

        // Assert
        cut.FindAll("a[href='/login']").Should().BeEmpty();
    }

    [Fact]
    public void NavMenu_WhenAuthenticatedAsUser_DoesNotRenderAdminDropdown()
    {
        // Arrange
        var authCtx = this.AddAuthorization();
        authCtx.SetAuthorized("alice@example.com");
        authCtx.SetRoles("Participant");

        // Act
        var cut = Render<NavMenu>();

        // Assert — Admin dropdown must be invisible for regular Users
        cut.FindAll("a[href='/admin/dashboard']").Should().BeEmpty();
    }

    // ── Authenticated administrator (Admin role) ──

    [Fact]
    public void NavMenu_WhenAuthenticatedAsAdmin_RendersAdminDropdown()
    {
        // Arrange
        var authCtx = this.AddAuthorization();
        authCtx.SetAuthorized("admin@example.com");
        authCtx.SetRoles("Admin");

        // Act
        var cut = Render<NavMenu>();

        // Assert — the Admin dropdown link to the dashboard must be visible
        cut.FindAll("a[href='/admin/dashboard']").Should().HaveCountGreaterThan(0);
    }

    [Fact]
    public void NavMenu_WhenAuthenticatedAsAdmin_RendersEventsManagementLink()
    {
        // Arrange
        var authCtx = this.AddAuthorization();
        authCtx.SetAuthorized("admin@example.com");
        authCtx.SetRoles("Admin");

        // Act
        var cut = Render<NavMenu>();

        // Assert
        cut.FindAll("a[href='/admin/events']").Should().HaveCountGreaterThan(0);
    }

    [Fact]
    public void NavMenu_WhenAuthenticatedAsAdmin_DoesNotRenderMyEventsLink()
    {
        // Arrange — Admin users don't see the participant "My Events" link
        var authCtx = this.AddAuthorization();
        authCtx.SetAuthorized("admin@example.com");
        authCtx.SetRoles("Admin");

        // Act
        var cut = Render<NavMenu>();

        // Assert
        cut.FindAll("a[href='/my-events']").Should().BeEmpty();
    }

    // ── Hamburger toggle interaction ─

    [Fact]
    public void HamburgerButton_WhenClicked_AddsShowClassToCollapse()
    {
        // Arrange
        this.AddAuthorization();
        var cut = Render<NavMenu>();

        // By default the collapse is hidden (no "show" class)
        cut.FindAll("div.collapse.show").Should().BeEmpty();

        // Act
        cut.Find("button.navbar-toggler").Click();

        // Assert — the "show" CSS class must be appended after one click
        cut.FindAll("div.collapse.show").Should().HaveCountGreaterThan(0);
    }

    [Fact]
    public void HamburgerButton_WhenClickedTwice_CollapseIsHiddenAgain()
    {
        // Arrange
        this.AddAuthorization();
        var cut = Render<NavMenu>();

        // Act
        cut.Find("button.navbar-toggler").Click(); // expand
        cut.Find("button.navbar-toggler").Click(); // collapse

        // Assert — two clicks should restore the collapsed state
        cut.FindAll("div.collapse.show").Should().BeEmpty();
    }
}
