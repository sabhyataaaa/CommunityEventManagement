using System.ComponentModel.DataAnnotations;
using CommunityEventManagement.Domain.Enums;

namespace CommunityEventManagement.Domain.Models;

/// <summary>Represents a community event.</summary>
public class Event : BaseEntity
{
    /// <summary>Primary key.</summary>
    public Guid EventId { get; set; } = Guid.NewGuid();

    /// <summary>Display name of the event.</summary>
    [Required, StringLength(200, MinimumLength = 3)]
    public string EventName { get; set; } = string.Empty;

    /// <summary>Detailed description of the event.</summary>
    [Required, StringLength(2000, MinimumLength = 10)]
    public string Description { get; set; } = string.Empty;

    /// <summary>Date on which the event takes place (UTC).</summary>
    [Required]
    public DateTime EventDate { get; set; }

    /// <summary>Time the event starts.</summary>
    public TimeSpan StartTime { get; set; }

    /// <summary>Time the event ends.</summary>
    public TimeSpan EndTime { get; set; }

    /// <summary>Current lifecycle status of the event.</summary>
    public EventStatus Status { get; set; } = EventStatus.Scheduled;

    // ── Navigation properties ──────────────────────────────────────────────
    public ICollection<Registration> Registrations { get; set; } = new List<Registration>();
    public ICollection<EventActivity> EventActivities { get; set; } = new List<EventActivity>();
    public ICollection<EventVenue> EventVenues { get; set; } = new List<EventVenue>();

    /// <inheritdoc/>
    public override string ToString() =>
        $"[Event] {EventName} on {EventDate:yyyy-MM-dd} ({Status})";
}
