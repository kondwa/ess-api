using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;

namespace Application.Services
{
    public class ApprovalService
    {
        private readonly IApprovalWorkflowRepository _workflowRepository;
        private readonly ITravelApplicationRepository _travelRepository;
        private readonly ILoanApplicationRepository _loanRepository;
        public ApprovalService(IApprovalWorkflowRepository workflowRepository, ITravelApplicationRepository travelRepository, ILoanApplicationRepository loanRepository)
        {
            _workflowRepository = workflowRepository;
            _travelRepository = travelRepository;
            _loanRepository = loanRepository;
        }
        public async Task StartTravelApproval(Guid travelApplicationId, Guid supervisorId, Guid hodId, Guid hrId, Guid financeId)
        {
            var application = await _travelRepository.GetByIdAsync(travelApplicationId)
                ?? throw new InvalidOperationException("Travel application not found.");
            application.Submit();

            List<ApprovalStageInstance> stages = new List<ApprovalStageInstance> {
                new(1,"Supervisor Approval", supervisorId),
                new(2,"HOD Approval", hodId),
                new(3,"HR Approval", hrId),
                new(4,"Finance Approval", financeId)
            };
            var workflow = new ApprovalWorkflowInstance(application.Id, ApplicationType.Travel, stages);

            await _workflowRepository.AddAsync(workflow);
            await _workflowRepository.SaveChangesAsync();
        }

        public async Task StartLoanApproval(Guid loanApplicationId, Guid supervisorId, Guid hrId, Guid financeId, Guid directorId)
        {
            var application = await _loanRepository.GetByIdAsync(loanApplicationId)
                ?? throw new InvalidOperationException("Loan application not found.");
            application.Submit();
            List<ApprovalStageInstance> stages = new List<ApprovalStageInstance> {
                new(1,"Supervisor Approval", supervisorId),
                new(2,"HR Approval", hrId),
                new(3,"Finance Approval", financeId),
                new(4,"Director Approval", directorId)
            };
            var workflow = new ApprovalWorkflowInstance(application.Id, ApplicationType.Loan, stages);
            await _workflowRepository.AddAsync(workflow);
            await _workflowRepository.SaveChangesAsync();
        }
        public async Task ApproveTravelAsync(Guid applicationId, Guid approverId, string? remarks)
        {
            var workflow = await GetWorkflowAsync(applicationId, ApplicationType.Travel);
            workflow.ApproveCurrentStage(approverId, remarks);

            if (workflow.Status == WorkflowStatus.Approved)
            {
                var application = await _travelRepository.GetByIdAsync(applicationId)
                    ?? throw new InvalidOperationException("Travel application not found.");
                application.MarkAsApproved();
            }
            await _workflowRepository.SaveChangesAsync();
        }
        public async Task RejectTravelAsync(Guid applicationId, Guid approverId, string? remarks)
        {
            var workflow = await GetWorkflowAsync(applicationId, ApplicationType.Travel);
            workflow.RejectCurrentStage(approverId, remarks);

            if (workflow.Status == WorkflowStatus.Rejected)
            {
                var application = await _travelRepository.GetByIdAsync(applicationId)
                    ?? throw new InvalidOperationException("Travel application not found.");
                application.MarkAsRejected();
            }
            await _workflowRepository.SaveChangesAsync();
        }

        public async Task ApproveLoanAsync(Guid applicationId, Guid approverId, string? remarks)
        {
            var workflow = await GetWorkflowAsync(applicationId, ApplicationType.Loan);

            workflow.ApproveCurrentStage(approverId, remarks);

            if (workflow.Status == WorkflowStatus.Approved)
            {
                var application = await _loanRepository.GetByIdAsync(applicationId)
                    ?? throw new InvalidOperationException("Loan application not found.");
                application.MarkAsApproved();
            }

            await _workflowRepository.SaveChangesAsync();
        }

        private async Task<ApprovalWorkflowInstance> GetWorkflowAsync(Guid applicationId, ApplicationType type)
        {
            return await _workflowRepository.GetApprovalWorkflowAsync(applicationId, type)
                ?? throw new InvalidOperationException("Active approval workflow not found.");
        }

        public async Task RejectLoanAsync(Guid applicationId, Guid approverId, string? remarks)
        {
            var workflow = await GetWorkflowAsync(applicationId, ApplicationType.Loan);

            workflow.RejectCurrentStage(approverId, remarks);

            if (workflow.Status == WorkflowStatus.Rejected)
            {
                var application = await _loanRepository.GetByIdAsync(applicationId)
                    ?? throw new InvalidOperationException("Loan application not found.");
                application.MarkAsRejected();
            }
            await _workflowRepository.SaveChangesAsync();
        }
        public async Task CancelTravelAsync(Guid applicationId)
        {
            {
                var workflow = await GetWorkflowAsync(applicationId, ApplicationType.Travel);
                workflow.Cancel();
                if (workflow.Status == WorkflowStatus.Canceled)
                {
                    var application = await _travelRepository.GetByIdAsync(applicationId)
                        ?? throw new InvalidOperationException("Travel application not found.");
                    application.Cancel();
                }
                await _workflowRepository.SaveChangesAsync();
            }
        }
        public async Task CancelLoanAsync(Guid applicationId)
        {
            var workflow = await GetWorkflowAsync(applicationId, ApplicationType.Loan);
            workflow.Cancel();
            if (workflow.Status == WorkflowStatus.Canceled)
            {
                var application = await _loanRepository.GetByIdAsync(applicationId)
                    ?? throw new InvalidOperationException("Loan application not found.");
                application.Cancel();
            }
            await _workflowRepository.SaveChangesAsync();
        }
    }
}
