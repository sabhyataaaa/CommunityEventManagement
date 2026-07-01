using System.ComponentModel.DataAnnotations;

namespace CommunityEventManagement.Domain.Models;

/// <summary>Represents a physical or virtual venue that can host events.</summary>
public class Venue : BaseEntity
{
    public Guid VenueId { get; set; } = Guid.NewGuid();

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

    // ── Navigation properties ──────────────────────────────────────────────
    public ICollection<EventVenue> EventVenues { get; set; } = new List<EventVenue>();

    /// <inheritdoc/>
    public override string ToString() => $"[Venue] {VenueName} (cap: {Capacity})";
}
