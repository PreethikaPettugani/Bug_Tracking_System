using BugTrackingSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace BugTrackingSystem.Data
{
    public class BugDbContext :DbContext
    {
        public BugDbContext(DbContextOptions<BugDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Bug> Bugs { get; set; }
        public DbSet<Project> Projects { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Bug>()
                .HasOne(b => b.Reporter)
                .WithMany()
                .HasForeignKey(b => b.ReporterId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Bug>()
                .HasOne(b => b.Assignee)
                .WithMany()
                .HasForeignKey(b => b.AssignedToUserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Bug>()
               .Property(b => b.Priority)
               .HasConversion<string>();

            modelBuilder.Entity<Bug>()
                .Property(b => b.Status)
                .HasConversion<string>();

        }

    }
}
