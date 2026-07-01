using CommunityEventManagement.Data.Repositories;
using CommunityEventManagement.Domain.Interfaces;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;

namespace CommunityEventManagement.Data.UnitOfWork;

/// <summary>
/// Unit of Work implementation — all repositories share the same DbContext,
/// guaranteeing all changes within a request are committed atomically.
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    private readonly ILoggerFactory _loggerFactory;
    private IDbContextTransaction? _transaction;

    // ── Lazy-initialised repositories ──────────────────────────────────────
    private IEventRepository? _events;
    private IParticipantRepository? _participants;
    private IRegistrationRepository? _registrations;
    private IVenueRepository? _venues;
    private IActivityRepository? _activities;

    public UnitOfWork(AppDbContext context, ILoggerFactory loggerFactory)
    {
        _context = context;
        _loggerFactory = loggerFactory;
    }

    public IEventRepository Events =>
        _events ??= new EventRepository(_context, _loggerFactory.CreateLogger<EventRepository>());

    public IParticipantRepository Participants =>
        _participants ??= new ParticipantRepository(_context, _loggerFactory.CreateLogger<ParticipantRepository>());

    public IRegistrationRepository Registrations =>
        _registrations ??= new RegistrationRepository(_context, _loggerFactory.CreateLogger<RegistrationRepository>());

    public IVenueRepository Venues =>
        _venues ??= new VenueRepository(_context, _loggerFactory.CreateLogger<VenueRepository>());

    public IActivityRepository Activities =>
        _activities ??= new ActivityRepository(_context, _loggerFactory.CreateLogger<ActivityRepository>());

    public async Task<int> SaveAsync() => await _context.SaveChangesAsync();

    public async Task BeginTransactionAsync()
    {
        _transaction = await _context.Database.BeginTransactionAsync();
    }

    public async Task CommitAsync()
    {
        try
        {
            await _context.SaveChangesAsync();
            if (_transaction != null)
                await _transaction.CommitAsync();
        }
        catch
        {
            await RollbackAsync();
            throw;
        }
        finally
        {
            if (_transaction != null)
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }
    }

    public async Task RollbackAsync()
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
        GC.SuppressFinalize(this);
    }
}
