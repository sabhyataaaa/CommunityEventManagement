using System.ComponentModel.DataAnnotations;
using CommunityEventManagement.Domain.Enums;

namespace CommunityEventManagement.Domain.Models;

/// <summary>Represents an activity offered at events (workshop, talk, game, etc.).</summary>
public class Activity : BaseEntity
{
    public Guid ActivityId { get; set; } = Guid.NewGuid();

    [Required, StringLength(200)]
    public string ActivityName { get; set; } = string.Empty;

    [StringLength(1000)]
    public string Description { get; set; } = string.Empty;

    public ActivityType ActivityType { get; set; } = ActivityType.Workshop;

    // ── Navigation properties ──────────────────────────────────────────────
    public ICollection<EventActivity> EventActivities { get; set; } = new List<EventActivity>();

    /// <inheritdoc/>
    public override string ToString() => $"[Activity] {ActivityName} ({ActivityType})";
}
