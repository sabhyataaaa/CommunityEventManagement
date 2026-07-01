using CommunityEventManagement.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace CommunityEventManagement.Business.DTOs;

/// <summary>DTO for creating a venue.</summary>
public class CreateVenueDto
{
    [Required, StringLength(200)]
    public string VenueName { get; set; } = string.Empty;

    [Required, StringLength(500)]
    public string Address { get; set; } = string.Empty;

    [Range(1, 100000)]
    public int Capacity { get; set; }

    [StringLength(150)]
    public string ContactPerson { get; set; } = string.Empty;

    [StringLength(20)]
    public string PhoneNumber { get; set; } = string.Empty;
}

/// <summary>Venue detail DTO.</summary>
public class VenueDetailDto
{
    public Guid VenueId { get; set; }
    public string VenueName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public string ContactPerson { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public int EventCount { get; set; }
}

/// <summary>DTO for creating an activity.</summary>
public class CreateActivityDto
{
    [Required, StringLength(200)]
    public string ActivityName { get; set; } = string.Empty;

    [StringLength(1000)]
    public string Description { get; set; } = string.Empty;

    public ActivityType ActivityType { get; set; } = ActivityType.Workshop;
}

/// <summary>Activity detail DTO.</summary>
public class ActivityDetailDto
{
    public Guid ActivityId { get; set; }
    public string ActivityName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public ActivityType ActivityType { get; set; }
    public string ActivityTypeName => ActivityType.ToString();
}
