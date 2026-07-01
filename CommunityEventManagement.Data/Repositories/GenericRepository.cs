using CommunityEventManagement.Domain.Interfaces;
using CommunityEventManagement.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CommunityEventManagement.Data.Repositories;

/// <summary>
/// Generic repository implementation using Entity Framework Core.
/// Provides standard CRUD operations with soft-delete support, paging, and logging.
/// </summary>
/// <typeparam name="T">Entity type inheriting from BaseEntity.</typeparam>
public class GenericRepository<T> : IRepository<T> where T : BaseEntity
{
    protected readonly AppDbContext _context;
    protected readonly DbSet<T> _dbSet;
    protected readonly ILogger _logger;

    public GenericRepository(AppDbContext context, ILogger logger)
    {
        _context = context;
        _dbSet = context.Set<T>();
        _logger = logger;
    }

    /// <inheritdoc/>
    public virtual async Task<T?> GetByIdAsync(Guid id)
    {
        try
        {
            return await _dbSet.FindAsync(id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving entity {Type} with id {Id}", typeof(T).Name, id);
            throw;
        }
    }

    /// <inheritdoc/>
    public virtual IQueryable<T> GetAll()
    {
        return _dbSet.AsQueryable();
    }

    /// <inheritdoc/>
    public virtual async Task AddAsync(T entity)
    {
        try
        {
            entity.CreatedDate = DateTime.UtcNow;
            await _dbSet.AddAsync(entity);
            _logger.LogInformation("Added new {Type}: {Entity}", typeof(T).Name, entity);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding entity {Type}", typeof(T).Name);
            throw;
        }
    }

    /// <inheritdoc/>
    public virtual void Update(T entity)
    {
        try
        {
            entity.ModifiedDate = DateTime.UtcNow;
            _dbSet.Attach(entity);
            _context.Entry(entity).State = EntityState.Modified;
            _logger.LogInformation("Updated {Type}: {Entity}", typeof(T).Name, entity);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating entity {Type}", typeof(T).Name);
            throw;
        }
    }

    /// <inheritdoc/>
    public virtual async Task DeleteAsync(Guid id)
    {
        try
        {
            var entity = await GetByIdAsync(id)
                ?? throw new InvalidOperationException($"Entity {typeof(T).Name} with id {id} not found.");
            entity.IsActive = false;
            entity.ModifiedDate = DateTime.UtcNow;
            _context.Entry(entity).State = EntityState.Modified;
            _logger.LogInformation("Soft-deleted {Type} with id {Id}", typeof(T).Name, id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting entity {Type} with id {Id}", typeof(T).Name, id);
            throw;
        }
    }

    /// <inheritdoc/>
    public virtual async Task<int> SaveAsync()
    {
        try
        {
            return await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException ex)
        {
            _logger.LogError(ex, "Concurrency conflict saving {Type}", typeof(T).Name);
            throw;
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Database update error saving {Type}", typeof(T).Name);
            throw;
        }
    }

    /// <inheritdoc/>
    public virtual async Task<IEnumerable<T>> GetPagedAsync(int pageNumber, int pageSize)
    {
        return await _dbSet
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    /// <inheritdoc/>
    public virtual async Task<int> CountAsync()
    {
        return await _dbSet.CountAsync();
    }
}
