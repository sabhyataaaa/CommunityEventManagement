using CommunityEventManagement.Business.DTOs;
using CommunityEventManagement.Business.Interfaces;
using CommunityEventManagement.Domain.Enums;
using CommunityEventManagement.Web.Components.Pages.Events;
using Microsoft.AspNetCore.Components;

namespace CommunityEventManagement.Web.Tests.Components.Pages;

/// <summary>
/// bUnit component tests for the Events listing page (Events.razor).
///
/// The page has three injected services (IEventService, IVenueService,
/// IActivityService) which are replaced with mocks registered in the
/// BunitContext DI container before each render.
///
/// Each test verifies exactly one rendering or interaction behaviour (SRP).
/// </summary>
public class EventsPageTests : BunitContext
{
    // ── Helpers ──────────────────────────────────────────────────────────────

    private readonly Mock<IEventService>    _eventServiceMock    = new();
    private readonly Mock<IVenueService>    _venueServiceMock    = new();
    private readonly Mock<IActivityService> _activityServiceMock = new();

    private static List<EventListDto> MakeEvents(int count) =>
        Enumerable.Range(1, count).Select(i => new EventListDto
        {
            EventId     = Guid.NewGuid(),
            EventName   = $"Event {i}",
            Description = $"Description {i}",
            EventDate   = DateTime.UtcNow.AddDays(i),
            Status      = EventStatus.Scheduled
        }).ToList();

    private static List<VenueDetailDto> MakeVenues(int count) =>
        Enumerable.Range(1, count).Select(i => new VenueDetailDto
        {
            VenueId   = Guid.NewGuid(),
            VenueName = $"Venue {i}",
            Address   = $"Address {i}",
            Capacity  = 100
        }).ToList();

    private void RegisterMocks()
    {
        Services.AddSingleton(_eventServiceMock.Object);
        Services.AddSingleton(_venueServiceMock.Object);
        Services.AddSingleton(_activityServiceMock.Object);
    }

    private void SetupDefaultMocks(
        List<EventListDto>?   events = null,
        List<VenueDetailDto>? venues = null)
    {
        _eventServiceMock
            .Setup(s => s.FilterEventsAsync(It.IsAny<EventFilterDto>()))
            .ReturnsAsync(events ?? []);

        _venueServiceMock
            .Setup(s => s.GetAllVenuesAsync())
            .ReturnsAsync(venues ?? []);
    }

    // ── Empty-state rendering ─────────────────────────────────────────────────

    [Fact]
    public async Task EventsPage_WhenNoEventsReturned_RendersNoEventsFoundHeading()
    {
        // Arrange
        RegisterMocks();
        SetupDefaultMocks(events: []);

        this.AddAuthorization();

        // Act
        var cut = Render<CommunityEventManagement.Web.Components.Pages.Events.Events>();
        await Task.Delay(200); // let async OnInitializedAsync finish
        cut.WaitForState(() => cut.FindAll("h5").Any(h => h.TextContent.Contains("No Events Found")));

        // Assert
        cut.Markup.Should().Contain("No Events Found");
    }

    [Fact]
    public async Task EventsPage_WhenNoEventsReturned_RendersDefaultEmptyStateMessage()
    {
        // Arrange
        RegisterMocks();
        SetupDefaultMocks(events: []);
        this.AddAuthorization();

        var cut = Render<CommunityEventManagement.Web.Components.Pages.Events.Events>();
        await Task.Delay(200);
        cut.WaitForState(() => cut.Markup.Contains("Sorry"));

        // Assert
        cut.Markup.Should().Contain("Sorry");
    }

    // ── Events-list rendering ─────────────────────────────────────────────────

    [Fact]
    public async Task EventsPage_WhenEventsExist_RendersEventCount()
    {
        // Arrange
        RegisterMocks();
        SetupDefaultMocks(events: MakeEvents(3));
        this.AddAuthorization();

        var cut = Render<CommunityEventManagement.Web.Components.Pages.Events.Events>();
        await Task.Delay(200);
        cut.WaitForState(() => cut.Markup.Contains("event(s) found"));

        // Assert
        cut.Markup.Should().Contain("3 event(s) found");
    }

    [Fact]
    public async Task EventsPage_WhenEventsExist_RendersEventCards()
    {
        // Arrange
        RegisterMocks();
        SetupDefaultMocks(events: MakeEvents(3));
        this.AddAuthorization();

        var cut = Render<CommunityEventManagement.Web.Components.Pages.Events.Events>();
        await Task.Delay(200);
        cut.WaitForState(() => cut.FindAll("div.event-card").Count == 3);

        // Assert
        cut.FindAll("div.event-card").Should().HaveCount(3);
    }

    // ── Admin-only "New Event" button ─────────────────────────────────────────

    [Fact]
    public async Task EventsPage_WhenAuthenticatedAsAdmin_RendersNewEventButton()
    {
        // Arrange
        RegisterMocks();
        SetupDefaultMocks();

        var authCtx = this.AddAuthorization();
        authCtx.SetAuthorized("admin@example.com");
        authCtx.SetRoles("Admin");

        var cut = Render<CommunityEventManagement.Web.Components.Pages.Events.Events>();
        await Task.Delay(200);
        cut.WaitForState(() => cut.FindAll("a[href='/admin/events/create']").Count > 0);

        // Assert
        cut.FindAll("a[href='/admin/events/create']").Should().HaveCountGreaterThan(0);
    }

    [Fact]
    public async Task EventsPage_WhenUnauthenticated_DoesNotRenderNewEventButton()
    {
        // Arrange
        RegisterMocks();
        SetupDefaultMocks();
        this.AddAuthorization(); // unauthenticated

        var cut = Render<CommunityEventManagement.Web.Components.Pages.Events.Events>();
        await Task.Delay(200);

        // Assert
        cut.FindAll("a[href='/admin/events/create']").Should().BeEmpty();
    }

    // ── Filter panel ───

    [Fact]
    public void EventsPage_AlwaysRendersSearchInput()
    {
        // Arrange
        RegisterMocks();
        SetupDefaultMocks();
        this.AddAuthorization();

        // Act
        var cut = Render<CommunityEventManagement.Web.Components.Pages.Events.Events>();

        // Assert — the search text input should always be present
        cut.FindAll("input[placeholder='Event name or description...']")
           .Should().HaveCountGreaterThan(0);
    }

    [Fact]
    public void EventsPage_AlwaysRendersDateInput()
    {
        // Arrange
        RegisterMocks();
        SetupDefaultMocks();
        this.AddAuthorization();

        // Act
        var cut = Render<CommunityEventManagement.Web.Components.Pages.Events.Events>();

        // Assert
        cut.FindAll("input[type='date']").Should().HaveCountGreaterThan(0);
    }

    [Fact]
    public void EventsPage_AlwaysRendersVenueSelect()
    {
        // Arrange
        RegisterMocks();
        SetupDefaultMocks();
        this.AddAuthorization();

        // Act
        var cut = Render<CommunityEventManagement.Web.Components.Pages.Events.Events>();

        // Assert — the first select element is the Venue dropdown
        cut.FindAll("select").Should().HaveCountGreaterThan(0);
    }

    [Fact]
    public async Task EventsPage_WhenVenuesExist_PopulatesVenueDropdown()
    {
        // Arrange
        RegisterMocks();
        SetupDefaultMocks(venues: MakeVenues(2));
        this.AddAuthorization();

        var cut = Render<CommunityEventManagement.Web.Components.Pages.Events.Events>();
        await Task.Delay(200);
        // 2 venue options + "All Venues" = 3 total options in the first select
        cut.WaitForState(() => cut.FindAll("select")[0].QuerySelectorAll("option").Length == 3);

        // Assert
        cut.FindAll("select")[0].QuerySelectorAll("option").Should().HaveCount(3);
    }
}
