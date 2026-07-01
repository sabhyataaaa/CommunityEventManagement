using CommunityEventManagement.Domain.Interfaces;
using CommunityEventManagement.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CommunityEventManagement.Data.Repositories;

/// <summary>Venue-specific repository operations with capacity checking.</summary>
public class VenueRepository : GenericRepository<Venue>, IVenueRepository
{
    public VenueRepository(AppDbContext context, ILogger<VenueRepository> logger)
        : base(context, logger) { }

    public async Task<IEnumerable<Venue>> GetAvailableVenuesAsync(int requiredCapacity)
    {
        return await _dbSet
            .Where(v => v.Capacity >= requiredCapacity)
            .OrderBy(v => v.Capacity)
            .ToListAsync();
    }

    public async Task<bool> VenueHasCapacityAsync(Guid venueId, int requiredCapacity)
    {
        var venue = await _dbSet.FindAsync(venueId);
        return venue != null && venue.Capacity >= requiredCapacity;
    }
}
