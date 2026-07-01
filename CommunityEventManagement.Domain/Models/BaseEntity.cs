using System.ComponentModel.DataAnnotations;
using CommunityEventManagement.Domain.Enums;

namespace CommunityEventManagement.Domain.Models;

/// <summary>Base class providing common audit properties for all entities.</summary>
public abstract class BaseEntity
{
    /// <summary>When the record was first created (UTC).</summary>
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    /// <summary>When the record was last modified (UTC).</summary>
    public DateTime? ModifiedDate { get; set; }

    /// <summary>Soft-delete flag; false means logically deleted.</summary>
    public bool IsActive { get; set; } = true;
}
