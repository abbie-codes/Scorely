using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Scorely.Models;

namespace Scorely.Data;

public class ScorelyDbContext(DbContextOptions<ScorelyDbContext> options) : IdentityDbContext<User>(options)
{
    public DbSet<League> Leagues { get; set; }
    public DbSet<LeagueMembership> LeagueMemberships { get; set; }
    public DbSet<GameWeek> GameWeeks { get; set; }
    public DbSet<Fixture> Fixtures { get; set; }
    public DbSet<Prediction> Predictions { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<League>()
            .HasIndex(l => l.InviteCode)
            .IsUnique();

        builder.Entity<League>()
            .HasOne(l => l.CreatedBy)
            .WithMany()
            .HasForeignKey(l => l.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<LeagueMembership>()
            .HasIndex(lm => new { lm.UserId, lm.LeagueId })
            .IsUnique();

        builder.Entity<Fixture>()
            .HasIndex(f => f.ExternalFixtureId);

        builder.Entity<Prediction>()
            .HasIndex(p => new { p.UserId, p.FixtureId })
            .IsUnique();
    }
}