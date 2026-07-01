using CommunityEventManagement.Domain.Enums;
using CommunityEventManagement.Domain.Models;

namespace CommunityEventManagement.Domain.Interfaces;

/// <summary>Activity-specific repository operations.</summary>
public interface IActivityRepository : IRepository<Activity>
{
    Task<IEnumerable<Activity>> GetActivitiesByTypeAsync(ActivityType activityType);
    Task<IEnumerable<Activity>> GetEventActivitiesAsync(Guid eventId);
}
