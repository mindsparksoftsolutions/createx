using Microsoft.EntityFrameworkCore;
using CreateX2026.Models;

namespace CreateX2026.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Registration> Registrations { get; set; }
        public DbSet<TeamMember> TeamMembers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("createx");

            modelBuilder.Entity<Registration>()
                .HasMany(r => r.TeamMembers)
                .WithOne(m => m.Registration)
                .HasForeignKey(m => m.RegistrationId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
