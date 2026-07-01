using CommunityEventManagement.Domain.Enums;

namespace CommunityEventManagement.Domain.Models;

/// <summary>Junction entity linking a participant to an event (registration record).</summary>
public class Registration : BaseEntity
{
    public Guid RegistrationId { get; set; } = Guid.NewGuid();

    public Guid EventId { get; set; }
    public Guid ParticipantId { get; set; }

    public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;

    public RegistrationStatus Status { get; set; } = RegistrationStatus.Registered;

    // ── Navigation properties ──────────────────────────────────────────────
    public Event Event { get; set; } = null!;
    public Participant Participant { get; set; } = null!;

    /// <inheritdoc/>
    public override string ToString() =>
        $"[Registration] Event={EventId} Participant={ParticipantId} Status={Status}";
}
