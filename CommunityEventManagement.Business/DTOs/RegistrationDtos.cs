using CommunityEventManagement.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace CommunityEventManagement.Business.DTOs;

/// <summary>DTO for registering a participant for an event.</summary>
public class RegisterForEventDto
{
    [Required]
    public Guid EventId { get; set; }

    [Required]
    public Guid ParticipantId { get; set; }
}

/// <summary>Detailed registration information including event and participant data.</summary>
public class RegistrationDetailDto
{
    public Guid RegistrationId { get; set; }
    public Guid EventId { get; set; }
    public string EventName { get; set; } = string.Empty;
    public DateTime EventDate { get; set; }
    public Guid ParticipantId { get; set; }
    public string ParticipantName { get; set; } = string.Empty;
    public string ParticipantEmail { get; set; } = string.Empty;
    public DateTime RegistrationDate { get; set; }
    public RegistrationStatus Status { get; set; }
}

/// <summary>Summary statistics for event registrations.</summary>
public class RegistrationStatsDto
{
    public Guid EventId { get; set; }
    public string EventName { get; set; } = string.Empty;
    public int TotalRegistrations { get; set; }
    public int CheckedIn { get; set; }
    public int Cancelled { get; set; }
    public int Active => TotalRegistrations - Cancelled;
}
