using AutoMapper;
using CommunityEventManagement.Business.DTOs;
using CommunityEventManagement.Business.Exceptions;
using CommunityEventManagement.Business.Mapping;
using CommunityEventManagement.Business.Services;
using CommunityEventManagement.Data;
using CommunityEventManagement.Domain.Enums;
using CommunityEventManagement.Domain.Interfaces;
using CommunityEventManagement.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace CommunityEventManagement.Tests.Services;

/// <summary>
/// Unit tests for EventService.
/// Uses Moq for IUnitOfWork isolation and an in-memory AutoMapper configuration.
/// Demonstrates SRP test design — each test verifies exactly one behaviour.
/// </summary>
public class EventServiceTests
{
    private readonly Mock<IUnitOfWork> _uow;
    private readonly IMapper _mapper;
    private readonly EventService _sut;

    public EventServiceTests()
    {
        _uow = new Mock<IUnitOfWork>(MockBehavior.Strict);

        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<EventMappingProfile>();
            cfg.AddProfile<VenueMappingProfile>();
            cfg.AddProfile<ActivityMappingProfile>();
            cfg.AddProfile<RegistrationMappingProfile>();
        });
        _mapper = config.CreateMapper();
        _sut = new EventService(_uow.Object, _mapper, NullLogger<EventService>.Instance);
    }

    // ── CreateEvent ─────────────────────────────────────────────────────────

    [Fact]
    public async Task CreateEvent_WithNoVenuesOrActivities_AddsAndSaves()
    {
        // Arrange
        var dto = new CreateEventDto
        {
            EventName = "Tech Summit",
            Description = "Annual technology summit for developers",
            EventDate = DateTime.UtcNow.AddDays(30),
            StartTime = new TimeSpan(9, 0, 0),
            EndTime = new TimeSpan(17, 0, 0),
            VenueIds = [],
            ActivityIds = []
        };

        Event? capturedEvent = null;

        _uow.Setup(u => u.Events.AddAsync(It.IsAny<Event>()))
            .Callback<Event>(e => capturedEvent = e)
            .Returns(Task.CompletedTask);

        _uow.Setup(u => u.SaveAsync()).ReturnsAsync(1);

        _uow.Setup(u => u.Events.GetEventWithAllDetailsAsync(It.IsAny<Guid>()))
            .ReturnsAsync(() => capturedEvent);

        // Act
        var result = await _sut.CreateEventAsync(dto);

        // Assert
        result.EventName.Should().Be("Tech Summit");
        _uow.Verify(u => u.Events.AddAsync(It.IsAny<Event>()), Times.Once);
        _uow.Verify(u => u.SaveAsync(), Times.Once);
    }

    [Fact]
    public async Task CreateEvent_WithInvalidVenueId_ThrowsNotFoundException()
    {
        // Arrange
        var venueId = Guid.NewGuid();
        var dto = new CreateEventDto
        {
            EventName = "Test Event",
            Description = "Test description here",
            EventDate = DateTime.UtcNow.AddDays(10),
            StartTime = new TimeSpan(9, 0, 0),
            EndTime = new TimeSpan(18, 0, 0),
            VenueIds = [venueId],
            ActivityIds = []
        };

        _uow.Setup(u => u.Events.AddAsync(It.IsAny<Event>())).Returns(Task.CompletedTask);
        _uow.Setup(u => u.Venues.GetByIdAsync(venueId)).ReturnsAsync((Venue?)null);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() => _sut.CreateEventAsync(dto));
    }

    // ── GetEvent ─────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetEvent_ExistingId_ReturnsMappedDto()
    {
        // Arrange
        var eventId = Guid.NewGuid();
        var ev = new Event
        {
            EventId = eventId,
            EventName = "Community Workshop",
            Description = "A hands-on community coding workshop",
            EventDate = DateTime.UtcNow.AddDays(7),
            Status = EventStatus.Scheduled,
            EventVenues = [],
            EventActivities = [],
            Registrations = []
        };

        _uow.Setup(u => u.Events.GetEventWithAllDetailsAsync(eventId)).ReturnsAsync(ev);

        // Act
        var result = await _sut.GetEventAsync(eventId);

        // Assert
        result.Should().NotBeNull();
        result!.EventId.Should().Be(eventId);
        result.EventName.Should().Be("Community Workshop");
    }

    [Fact]
    public async Task GetEvent_NonExistentId_ReturnsNull()
    {
        // Arrange
        var id = Guid.NewGuid();
        _uow.Setup(u => u.Events.GetEventWithAllDetailsAsync(id)).ReturnsAsync((Event?)null);

        // Act
        var result = await _sut.GetEventAsync(id);

        // Assert
        result.Should().BeNull();
    }

    // ── DeleteEvent ──────────────────────────────────────────────────────────

    [Fact]
    public async Task DeleteEvent_CallsDeleteAndSave()
    {
        // Arrange
        var id = Guid.NewGuid();
        _uow.Setup(u => u.Events.DeleteAsync(id)).Returns(Task.CompletedTask);
        _uow.Setup(u => u.SaveAsync()).ReturnsAsync(1);

        // Act
        await _sut.DeleteEventAsync(id);

        // Assert
        _uow.Verify(u => u.Events.DeleteAsync(id), Times.Once);
        _uow.Verify(u => u.SaveAsync(), Times.Once);
    }

    // ── FilterEvents ─────────────────────────────────────────────────────────

    [Fact]
    public async Task FilterEvents_ReturnsAllWhenNoFiltersApplied()
    {
        // Arrange
        var events = new List<Event>
        {
            new() { EventId = Guid.NewGuid(), EventName = "Event A", Description = "Description A",
                    EventDate = DateTime.UtcNow.AddDays(5), Status = EventStatus.Scheduled,
                    EventVenues = [], EventActivities = [], Registrations = [] },
            new() { EventId = Guid.NewGuid(), EventName = "Event B", Description = "Description B",
                    EventDate = DateTime.UtcNow.AddDays(10), Status = EventStatus.Scheduled,
                    EventVenues = [], EventActivities = [], Registrations = [] }
        };

        _uow.Setup(u => u.Events.FilterEventsAsync(null, null, null, null, null))
            .ReturnsAsync(events);

        // Act
        var result = await _sut.FilterEventsAsync(new EventFilterDto());

        // Assert
        result.Should().HaveCount(2);
    }
}
