namespace CommunityEventManagement.Domain.Models;

/// <summary>Join table entity linking Events to Activities (many-to-many).</summary>
public class EventActivity
{
    public Guid EventId { get; set; }
    public Guid ActivityId { get; set; }

    // ── Navigation properties ──────────────────────────────────────────────
    public Event Event { get; set; } = null!;
    public Activity Activity { get; set; } = null!;
}
