using CommunityEventManagement.Domain.Enums;
using CommunityEventManagement.Domain.Interfaces;
using CommunityEventManagement.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CommunityEventManagement.Data.Repositories;

/// <summary>Activity-specific repository operations including type filtering and event-based queries.</summary>
public class ActivityRepository : GenericRepository<Activity>, IActivityRepository
{
    public ActivityRepository(AppDbContext context, ILogger<ActivityRepository> logger)
        : base(context, logger) { }

    public async Task<IEnumerable<Activity>> GetActivitiesByTypeAsync(ActivityType activityType)
    {
        return await _dbSet
            .Where(a => a.ActivityType == activityType)
            .OrderBy(a => a.ActivityName)
            .ToListAsync();
    }

    public async Task<IEnumerable<Activity>> GetEventActivitiesAsync(Guid eventId)
    {
        return await _context.EventActivities
            .Where(ea => ea.EventId == eventId)
            .Include(ea => ea.Activity)
            .Select(ea => ea.Activity)
            .ToListAsync();
    }
}
