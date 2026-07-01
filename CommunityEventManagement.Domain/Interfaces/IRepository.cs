namespace CommunityEventManagement.Domain.Interfaces;

/// <summary>
/// Generic repository interface providing standard CRUD operations for any entity type.
/// Follows the Repository pattern and supports async operations.
/// </summary>
/// <typeparam name="T">The entity type managed by this repository.</typeparam>
public interface IRepository<T> where T : class
{
    /// <summary>Retrieves an entity by its primary key.</summary>
    Task<T?> GetByIdAsync(Guid id);

    /// <summary>Returns a queryable sequence of all active entities.</summary>
    IQueryable<T> GetAll();

    /// <summary>Adds a new entity to the data store.</summary>
    Task AddAsync(T entity);

    /// <summary>Marks an entity as modified so its changes are saved.</summary>
    void Update(T entity);

    /// <summary>Soft-deletes an entity by marking IsActive = false.</summary>
    Task DeleteAsync(Guid id);

    /// <summary>Persists all pending changes to the data store.</summary>
    Task<int> SaveAsync();

    /// <summary>Returns a paged subset of entities.</summary>
    Task<IEnumerable<T>> GetPagedAsync(int pageNumber, int pageSize);

    /// <summary>Returns the count of active entities.</summary>
    Task<int> CountAsync();
}
