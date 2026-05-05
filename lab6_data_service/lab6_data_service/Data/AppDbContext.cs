using lab6_data_service.Data.Entities;
using System.Collections.Generic;
using System.Reflection.Emit;
using Microsoft.EntityFrameworkCore;

namespace lab6_data_service.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<PlantEntity> Plants => Set<PlantEntity>();
        public DbSet<NodeEntity> Nodes => Set<NodeEntity>();
        public DbSet<FlowEntity> Flows => Set<FlowEntity>();
        public DbSet<PeriodEntity> Periods => Set<PeriodEntity>();
        public DbSet<MeasurementEntity> Measurements => Set<MeasurementEntity>();
        public DbSet<BalanceResultEntity> BalanceResults => Set<BalanceResultEntity>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PlantEntity>()
                .HasMany(x => x.Nodes)
                .WithOne(x => x.Plant)
                .HasForeignKey(x => x.PlantId);

            modelBuilder.Entity<PlantEntity>()
                .HasMany(x => x.Flows)
                .WithOne(x => x.Plant)
                .HasForeignKey(x => x.PlantId);

            modelBuilder.Entity<PlantEntity>()
                .HasMany(x => x.Periods)
                .WithOne(x => x.Plant)
                .HasForeignKey(x => x.PlantId);

            modelBuilder.Entity<PeriodEntity>()
                .HasMany(x => x.Measurements)
                .WithOne(x => x.Period)
                .HasForeignKey(x => x.PeriodId);

            modelBuilder.Entity<PeriodEntity>()
                .HasMany(x => x.BalanceResults)
                .WithOne(x => x.Period)
                .HasForeignKey(x => x.PeriodId);

            modelBuilder.Entity<NodeEntity>()
                .HasIndex(x => new { x.PlantId, x.Code })
                .IsUnique();

            modelBuilder.Entity<FlowEntity>()
                .HasIndex(x => new { x.PlantId, x.Code })
                .IsUnique();

            modelBuilder.Entity<MeasurementEntity>()
                .HasIndex(x => new { x.PeriodId, x.FlowCode })
                .IsUnique();
        }
    }
}
