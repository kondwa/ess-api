using Domain.Entities;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces
{
    public interface IApprovalWorkflowRepository
    {
        Task<ApprovalWorkflowInstance?> GetApprovalWorkflowAsync(Guid applicationId, ApplicationType applicationType);
        Task AddAsync(ApprovalWorkflowInstance instance);
        Task SaveChangesAsync();
    }
}
