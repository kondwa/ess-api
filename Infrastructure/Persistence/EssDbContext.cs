using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence
{
    public class EssDbContext : DbContext
    {
        public EssDbContext(DbContextOptions<EssDbContext> options) : base(options)
        {
        }
        public DbSet<TravelApplication> TravelApplications => Set<TravelApplication>();
        public DbSet<LoanApplication> LoanApplications => Set<LoanApplication>();
        public DbSet<ApprovalWorkflowInstance> ApprovalWorkflowInstances => Set<ApprovalWorkflowInstance>();
        public DbSet<ApprovalStageInstance> ApprovalStageInstances => Set<ApprovalStageInstance>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TravelApplication>(entity =>
            {
                entity.ToTable("TravelApplications");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.EmployeeId).IsRequired();
                entity.Property(e => e.Destination).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Purpose).IsRequired().HasMaxLength(500);
                entity.Property(e => e.DepartureDate).IsRequired();
                entity.Property(e => e.ReturnDate).IsRequired();
                entity.Property(e => e.Status).IsRequired().HasConversion<int>();
                entity.Property(e => e.CreatedAt).IsRequired();
            });
            modelBuilder.Entity<LoanApplication>(entity =>
            {
                entity.ToTable("LoanApplications");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.EmployeeId).IsRequired();
                entity.Property(e => e.Amount).IsRequired().HasColumnType("decimal(18,2)");
                entity.Property(e => e.RepaymentMonths).IsRequired();
                entity.Property(e => e.Status).IsRequired().HasConversion<int>();
                entity.Property(e => e.CreatedAt).IsRequired();
            });
            modelBuilder.Entity<ApprovalWorkflowInstance>(entity =>
            {
                entity.ToTable("ApprovalWorkflowInstances");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.ApplicationId).IsRequired();
                entity.Property(e => e.ApplicationType).IsRequired().HasConversion<int>();
                entity.Property(e => e.Status).IsRequired().HasConversion<int>();
                entity.Property(e => e.StartedAt).IsRequired();
                entity.Property(e => e.CompletedAt);
                entity.Property(e => e.CurrentStageNo).IsRequired();
                entity.HasMany(e => e.Stages)
                    .WithOne()
                    .HasForeignKey(s => s.WorkflowInstanceId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.Navigation(e => e.Stages)
                    .UsePropertyAccessMode(PropertyAccessMode.Field)
                    .AutoInclude();
            });
            modelBuilder.Entity<ApprovalStageInstance>(entity =>
            {
                entity.ToTable("ApprovalStageInstances");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.WorkflowInstanceId).IsRequired();
                entity.Property(e => e.StageNo).IsRequired();
                entity.Property(e => e.StageName).IsRequired().HasMaxLength(150);
                entity.Property(e => e.ApproverId);
                entity.Property(e => e.Status).IsRequired().HasConversion<int>();
                entity.Property(e => e.Remarks).HasMaxLength(1000);
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
