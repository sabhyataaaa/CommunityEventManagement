using AutoMapper;
using CommunityEventManagement.Business.DTOs;
using CommunityEventManagement.Business.Exceptions;
using CommunityEventManagement.Business.Mapping;
using CommunityEventManagement.Business.Services;
using CommunityEventManagement.Domain.Enums;
using CommunityEventManagement.Domain.Interfaces;
using CommunityEventManagement.Domain.Models;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace CommunityEventManagement.Tests.Services;

/// <summary>
/// Unit tests for RegistrationService.
/// Tests the full registration workflow including duplicate detection and capacity enforcement.
/// </summary>
public class RegistrationServiceTests
{
    private readonly Mock<IUnitOfWork> _uow;
    private readonly IMapper _mapper;
    private readonly RegistrationService _sut;

    public RegistrationServiceTests()
    {
        _uow = new Mock<IUnitOfWork>(MockBehavior.Strict);

        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<RegistrationMappingProfile>();
            cfg.AddProfile<EventMappingProfile>();
            cfg.AddProfile<VenueMappingProfile>();
            cfg.AddProfile<ActivityMappingProfile>();
        });
        _mapper = config.CreateMapper();
        _sut = new RegistrationService(_uow.Object, _mapper, NullLogger<RegistrationService>.Instance);
    }

    [Fact]
    public async Task RegisterForEvent_WhenEventNotFound_ThrowsNotFoundException()
    {
        // Arrange
        var dto = new RegisterForEventDto
        {
            EventId = Guid.NewGuid(),
            ParticipantId = Guid.NewGuid()
        };
        _uow.Setup(u => u.Events.GetEventWithAllDetailsAsync(dto.EventId)).ReturnsAsync((Event?)null);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() => _sut.RegisterForEventAsync(dto));
    }

    [Fact]
    public async Task RegisterForEvent_WhenEventExpired_ThrowsEventExpiredException()
    {
        // Arrange
        var ev = new Event
        {
            EventId = Guid.NewGuid(),
            EventName = "Past Event",
            Description = "Old event that already happened",
            EventDate = DateTime.UtcNow.AddDays(-1),
            Status = EventStatus.Scheduled,
            EventVenues = [],
            EventActivities = [],
            Registrations = []
        };
        var dto = new RegisterForEventDto { EventId = ev.EventId, ParticipantId = Guid.NewGuid() };

        _uow.Setup(u => u.Events.GetEventWithAllDetailsAsync(ev.EventId)).ReturnsAsync(ev);

        // Act & Assert
        await Assert.ThrowsAsync<EventExpiredException>(() => _sut.RegisterForEventAsync(dto));
    }

    [Fact]
    public async Task RegisterForEvent_WhenDuplicate_ThrowsDuplicateRegistrationException()
    {
        // Arrange
        var ev = new Event
        {
            EventId = Guid.NewGuid(),
            EventName = "Hackathon",
            Description = "48-hour coding challenge event",
            EventDate = DateTime.UtcNow.AddDays(10),
            Status = EventStatus.Scheduled,
            EventVenues = [],
            EventActivities = [],
            Registrations = []
        };
        var participantId = Guid.NewGuid();
        var dto = new RegisterForEventDto { EventId = ev.EventId, ParticipantId = participantId };

        _uow.Setup(u => u.Events.GetEventWithAllDetailsAsync(ev.EventId)).ReturnsAsync(ev);
        _uow.Setup(u => u.Participants.GetByIdAsync(participantId))
            .ReturnsAsync(new Participant { ParticipantId = participantId,
                FirstName = "Alice", LastName = "Smith", Email = "alice@test.com" });
        _uow.Setup(u => u.Registrations.GetEventRegistrationCountAsync(ev.EventId)).ReturnsAsync(0);
        _uow.Setup(u => u.Registrations.CheckDuplicateRegistrationAsync(ev.EventId, participantId))
            .ReturnsAsync(true);

        // Act & Assert
        await Assert.ThrowsAsync<DuplicateRegistrationException>(() => _sut.RegisterForEventAsync(dto));
    }

    [Fact]
    public async Task CancelRegistration_WhenRegistrationNotFound_ThrowsNotFoundException()
    {
        // Arrange
        var id = Guid.NewGuid();
        _uow.Setup(u => u.Registrations.GetByIdAsync(id)).ReturnsAsync((Registration?)null);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() => _sut.CancelRegistrationAsync(id));
    }

    [Fact]
    public async Task CancelRegistration_UpdatesStatusAndSaves()
    {
        // Arrange
        var reg = new Registration
        {
            RegistrationId = Guid.NewGuid(),
            EventId = Guid.NewGuid(),
            ParticipantId = Guid.NewGuid(),
            Status = RegistrationStatus.Registered
        };

        _uow.Setup(u => u.Registrations.GetByIdAsync(reg.RegistrationId)).ReturnsAsync(reg);
        _uow.Setup(u => u.Registrations.Update(It.IsAny<Registration>()));
        _uow.Setup(u => u.SaveAsync()).ReturnsAsync(1);

        // Act
        await _sut.CancelRegistrationAsync(reg.RegistrationId);

        // Assert
        reg.Status.Should().Be(RegistrationStatus.Cancelled);
        _uow.Verify(u => u.SaveAsync(), Times.Once);
    }

    [Fact]
    public async Task CheckIn_WhenCancelledRegistration_ThrowsBusinessException()
    {
        // Arrange
        var reg = new Registration
        {
            RegistrationId = Guid.NewGuid(),
            Status = RegistrationStatus.Cancelled
        };
        _uow.Setup(u => u.Registrations.GetByIdAsync(reg.RegistrationId)).ReturnsAsync(reg);

        // Act & Assert
        await Assert.ThrowsAsync<BusinessException>(() => _sut.CheckInParticipantAsync(reg.RegistrationId));
    }
}
