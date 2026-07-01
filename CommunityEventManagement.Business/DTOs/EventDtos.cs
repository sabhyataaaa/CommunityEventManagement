using CommunityEventManagement.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace CommunityEventManagement.Business.DTOs;

/// <summary>DTO for creating a new event.</summary>
public class CreateEventDto
{
    [Required, StringLength(200, MinimumLength = 3)]
    public string EventName { get; set; } = string.Empty;

    [Required, StringLength(2000, MinimumLength = 10)]
    public string Description { get; set; } = string.Empty;

    [Required]
    public DateTime EventDate { get; set; } = DateTime.UtcNow.AddDays(7);

    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }

    public List<Guid> VenueIds { get; set; } = new();
    public List<Guid> ActivityIds { get; set; } = new();
}

/// <summary>DTO for updating an existing event.</summary>
public class UpdateEventDto : CreateEventDto
{
    public Guid EventId { get; set; }
    public EventStatus Status { get; set; }
}

/// <summary>Lightweight DTO for event list views.</summary>
public class EventListDto
{
    public Guid EventId { get; set; }
    public string EventName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime EventDate { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public EventStatus Status { get; set; }
    public int ParticipantCount { get; set; }
    public string VenueNames { get; set; } = string.Empty;
    public string ActivityNames { get; set; } = string.Empty;
}

/// <summary>Full event detail DTO including related entities.</summary>
public class EventDetailDto : EventListDto
{
    public DateTime CreatedDate { get; set; }
    public List<VenueDetailDto> Venues { get; set; } = new();
    public List<ActivityDetailDto> Activities { get; set; } = new();
    public List<RegistrationDetailDto> Registrations { get; set; } = new();
}

/// <summary>DTO for event filtering/search requests.</summary>
public class EventFilterDto
{
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public Guid? VenueId { get; set; }
    public ActivityType? ActivityType { get; set; }
    public string? SearchTerm { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
