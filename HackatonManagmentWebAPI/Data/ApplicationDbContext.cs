using HackatonManagmentWebAPI.Entities;
using Microsoft.EntityFrameworkCore;

namespace HackatonManagmentWebAPI.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<Group> Groups { get; set; }
    public DbSet<Participant> Participants { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Participant>().HasIndex(p => p.Email).IsUnique();
        modelBuilder.Entity<Participant>().HasIndex(p => p.Password).IsUnique();
        modelBuilder.Entity<Group>().HasIndex(g => g.GroupNick).IsUnique();
        modelBuilder.Entity<Group>().HasMany<Participant>(g => g.Participants).WithOne(p => p.Group)
            .HasForeignKey(p => p.GroupId).OnDelete(DeleteBehavior.Cascade);
    }
}