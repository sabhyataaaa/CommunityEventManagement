using System.ComponentModel.DataAnnotations;
using CommunityEventManagement.Domain.Enums;

namespace CommunityEventManagement.Domain.Models;

/// <summary>Represents a registered participant / user in the system.</summary>
public class Participant : BaseEntity
{
    public Guid ParticipantId { get; set; } = Guid.NewGuid();

    [Required, StringLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string LastName { get; set; } = string.Empty;

    [Required, StringLength(256), EmailAddress]
    public string Email { get; set; } = string.Empty;

    [StringLength(20)]
    public string PhoneNumber { get; set; } = string.Empty;

    /// <summary>BCrypt-hashed password.</summary>
    public string PasswordHash { get; set; } = string.Empty;

    /// <summary>Role assigned to the participant.</summary>
    public UserRole Role { get; set; } = UserRole.User;

    public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;

    // ── Navigation properties ──────────────────────────────────────────────
    public ICollection<Registration> Registrations { get; set; } = new List<Registration>();

    /// <summary>Full display name.</summary>
    public string FullName => $"{FirstName} {LastName}";

    /// <inheritdoc/>
    public override string ToString() => $"[Participant] {FullName} <{Email}>";
}
