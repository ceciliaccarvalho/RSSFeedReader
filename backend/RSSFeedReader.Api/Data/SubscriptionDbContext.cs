using Microsoft.EntityFrameworkCore;
using RSSFeedReader.Api.Models;

namespace RSSFeedReader.Api.Data;

public sealed class SubscriptionDbContext(DbContextOptions<SubscriptionDbContext> options)
    : DbContext(options)
{
    public DbSet<Subscription> Subscriptions => Set<Subscription>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Subscription>(entity =>
        {
            entity.ToTable("Subscriptions");
            entity.HasKey(subscription => subscription.Id);
            entity.Property(subscription => subscription.Url).IsRequired();
            entity.HasIndex(subscription => subscription.Url).IsUnique();
        });
    }
}
