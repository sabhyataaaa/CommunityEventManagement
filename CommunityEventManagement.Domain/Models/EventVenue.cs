namespace CommunityEventManagement.Domain.Models;

/// <summary>Join table entity linking Events to Venues (many-to-many).</summary>
public class EventVenue
{
    public Guid EventId { get; set; }
    public Guid VenueId { get; set; }

    // ── Navigation properties ──────────────────────────────────────────────
    public Event Event { get; set; } = null!;
    public Venue Venue { get; set; } = null!;
}
