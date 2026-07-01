using CommunityEventManagement.Domain.Models;

namespace CommunityEventManagement.Domain.Interfaces;

/// <summary>Venue-specific repository operations.</summary>
public interface IVenueRepository : IRepository<Venue>
{
    Task<IEnumerable<Venue>> GetAvailableVenuesAsync(int requiredCapacity);
    Task<bool> VenueHasCapacityAsync(Guid venueId, int requiredCapacity);
}
