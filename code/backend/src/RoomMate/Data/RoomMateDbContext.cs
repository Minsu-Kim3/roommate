using Microsoft.EntityFrameworkCore;
using RoomMate.Models;

namespace RoomMate.Data;

public class RoomMateDbContext : DbContext
{
    public RoomMateDbContext(DbContextOptions<RoomMateDbContext> options)
        : base(options)
    {
    }

    // Database tables
    public DbSet<User> Users => Set<User>();
    public DbSet<Profile> Profiles => Set<Profile>();
    public DbSet<RoommateRequest> RoommateRequests => Set<RoommateRequest>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // One User can have one Profile
        modelBuilder.Entity<User>()
            .HasOne(u => u.Profile)
            .WithOne(p => p.User)
            .HasForeignKey<Profile>(p => p.UserId);

        // A user can send multiple requests
        modelBuilder.Entity<RoommateRequest>()
            .HasOne(r => r.Sender)
            .WithMany()
            .HasForeignKey(r => r.SenderId)
            .OnDelete(DeleteBehavior.Restrict);

        // A user can receive multiple requests
        modelBuilder.Entity<RoommateRequest>()
            .HasOne(r => r.Receiver)
            .WithMany()
            .HasForeignKey(r => r.ReceiverId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}