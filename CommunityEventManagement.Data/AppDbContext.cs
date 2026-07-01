using CommunityEventManagement.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace CommunityEventManagement.Data;

/// <summary>
/// Entity Framework Core database context for the Community Event Management system.
/// Configures all entities, relationships, and constraints using Fluent API.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // ── DbSets ─────────────────────────────────────────────────────────────
    public DbSet<Event> Events => Set<Event>();
    public DbSet<Participant> Participants => Set<Participant>();
    public DbSet<Venue> Venues => Set<Venue>();
    public DbSet<Activity> Activities => Set<Activity>();
    public DbSet<Registration> Registrations => Set<Registration>();
    public DbSet<EventActivity> EventActivities => Set<EventActivity>();
    public DbSet<EventVenue> EventVenues => Set<EventVenue>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ── Event ──────────────────────────────────────────────────────────
        modelBuilder.Entity<Event>(e =>
        {
            e.HasKey(x => x.EventId);
            e.Property(x => x.EventName).IsRequired().HasMaxLength(200);
            e.Property(x => x.Description).IsRequired().HasMaxLength(2000);
            e.Property(x => x.Status).HasConversion<string>();
            e.HasQueryFilter(x => x.IsActive);
        });

        // ── Participant ────────────────────────────────────────────────────
        modelBuilder.Entity<Participant>(p =>
        {
            p.HasKey(x => x.ParticipantId);
            p.Property(x => x.Email).IsRequired().HasMaxLength(256);
            p.HasIndex(x => x.Email).IsUnique();
            p.Property(x => x.FirstName).IsRequired().HasMaxLength(100);
            p.Property(x => x.LastName).IsRequired().HasMaxLength(100);
            p.Property(x => x.PhoneNumber).HasMaxLength(20);
            p.Property(x => x.Role).HasConversion<string>();
            p.HasQueryFilter(x => x.IsActive);
        });

        // ── Venue ──────────────────────────────────────────────────────────
        modelBuilder.Entity<Venue>(v =>
        {
            v.HasKey(x => x.VenueId);
            v.Property(x => x.VenueName).IsRequired().HasMaxLength(200);
            v.Property(x => x.Address).IsRequired().HasMaxLength(500);
            v.HasQueryFilter(x => x.IsActive);
        });

        // ── Activity ───────────────────────────────────────────────────────
        modelBuilder.Entity<Activity>(a =>
        {
            a.HasKey(x => x.ActivityId);
            a.Property(x => x.ActivityName).IsRequired().HasMaxLength(200);
            a.Property(x => x.ActivityType).HasConversion<string>();
            a.HasQueryFilter(x => x.IsActive);
        });

        // ── Registration (Event ↔ Participant) ─────────────────────────────
        modelBuilder.Entity<Registration>(r =>
        {
            r.HasKey(x => x.RegistrationId);
            r.Property(x => x.Status).HasConversion<string>();
            r.HasOne(x => x.Event)
             .WithMany(x => x.Registrations)
             .HasForeignKey(x => x.EventId)
             .OnDelete(DeleteBehavior.Cascade);
            r.HasOne(x => x.Participant)
             .WithMany(x => x.Registrations)
             .HasForeignKey(x => x.ParticipantId)
             .OnDelete(DeleteBehavior.Cascade);
            r.HasIndex(x => new { x.EventId, x.ParticipantId }).IsUnique();
            r.HasQueryFilter(x => x.IsActive);
        });

        // ── EventActivity (Event ↔ Activity) ───────────────────────────────
        modelBuilder.Entity<EventActivity>(ea =>
        {
            ea.HasKey(x => new { x.EventId, x.ActivityId });
            ea.HasOne(x => x.Event)
              .WithMany(x => x.EventActivities)
              .HasForeignKey(x => x.EventId)
              .OnDelete(DeleteBehavior.Cascade);
            ea.HasOne(x => x.Activity)
              .WithMany(x => x.EventActivities)
              .HasForeignKey(x => x.ActivityId)
              .OnDelete(DeleteBehavior.Cascade);
        });

        // ── EventVenue (Event ↔ Venue) ─────────────────────────────────────
        modelBuilder.Entity<EventVenue>(ev =>
        {
            ev.HasKey(x => new { x.EventId, x.VenueId });
            ev.HasOne(x => x.Event)
              .WithMany(x => x.EventVenues)
              .HasForeignKey(x => x.EventId)
              .OnDelete(DeleteBehavior.Cascade);
            ev.HasOne(x => x.Venue)
              .WithMany(x => x.EventVenues)
              .HasForeignKey(x => x.VenueId)
              .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
