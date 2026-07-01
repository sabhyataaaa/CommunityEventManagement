namespace CommunityEventManagement.Domain.Interfaces;

/// <summary>
/// Unit of Work pattern — coordinates multiple repositories in a single transaction.
/// All repositories share the same DbContext instance, ensuring atomicity.
/// </summary>
public interface IUnitOfWork : IDisposable
{
    IEventRepository Events { get; }
    IParticipantRepository Participants { get; }
    IRegistrationRepository Registrations { get; }
    IVenueRepository Venues { get; }
    IActivityRepository Activities { get; }

    /// <summary>Saves all pending changes across repositories.</summary>
    Task<int> SaveAsync();

    /// <summary>Begins a database transaction.</summary>
    Task BeginTransactionAsync();

    /// <summary>Commits the current transaction.</summary>
    Task CommitAsync();

    /// <summary>Rolls back the current transaction.</summary>
    Task RollbackAsync();
}
