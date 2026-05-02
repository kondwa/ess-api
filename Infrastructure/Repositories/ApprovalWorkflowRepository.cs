using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class ApprovalWorkflowRepository : IApprovalWorkflowRepository
    {
        private readonly EssDbContext context;
        
        public ApprovalWorkflowRepository(EssDbContext context)
        {
            this.context = context;
        }

        public async Task AddAsync(ApprovalWorkflowInstance instance)
        {
            await context.ApprovalWorkflowInstances.AddAsync(instance);
        }

        public async Task<ApprovalWorkflowInstance?> GetApprovalWorkflowAsync(Guid applicationId, ApplicationType applicationType)
        {
            return await context.ApprovalWorkflowInstances
                .Include(x => x.Stages)
                .FirstOrDefaultAsync(w =>
                    w.ApplicationId == applicationId &&
                    w.ApplicationType == applicationType &&
                    w.Status == WorkflowStatus.InProgress);
        }

        public async Task SaveChangesAsync()
        {
            await context.SaveChangesAsync();
        }
    }
}
