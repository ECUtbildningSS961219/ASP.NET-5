using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Data.Entities;

namespace Data.Contexts
{
    public class DataContext : IdentityDbContext<MemberEntity>
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options) { }

        public DbSet<MemberEntity> Members { get; set; } = null!;
        public DbSet<MemberAddressEntity> MemberAddresses { get; set; }
        public DbSet<ProjectEntity> Projects { get; set; } = null!;
        public DbSet<StatusEntity> Statuses { get; set; } = null!;
        public DbSet<TeamMemberEntity> TeamMembers { get; set; }
        public DbSet<TeamMemberAddressEntity> TeamMemberAddresses { get; set; }
        public DbSet<NotificationEntity> Notifications { get; set; }
        public DbSet<ClientEntity> Clients { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<StatusEntity>().HasData(
                new StatusEntity { Id = 1, StatusName = "Started" },
                new StatusEntity { Id = 2, StatusName = "Completed" },
                new StatusEntity { Id = 3, StatusName = "Not Started" }
            );

            builder.Entity<ProjectEntity>()
                .Property(p => p.Budget)
                .HasPrecision(18, 2);

            builder.Entity<MemberEntity>()
                .HasOne(m => m.Address)
                .WithOne(a => a.Member)
                .HasForeignKey<MemberAddressEntity>(a => a.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<ProjectEntity>()
                .HasOne(p => p.Client)
                .WithMany(c => c.Projects)
                .HasForeignKey(p => p.ClientId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.Entity<ProjectEntity>()
                .HasOne(p => p.Status)
                .WithMany(s => s.Projects)
                .HasForeignKey(p => p.StatusId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<ProjectEntity>()
                .HasMany(p => p.Members)
                .WithMany(m => m.Projects)
                .UsingEntity(j => j.ToTable("ProjectTeamMembers"));
        }
    }
}
