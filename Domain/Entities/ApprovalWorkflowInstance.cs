using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class ApprovalWorkflowInstance
    {
        private readonly List<ApprovalStageInstance> _stages = new();
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid ApplicationId { get; set; }
        public ApplicationType ApplicationType { get; set; }
        public WorkflowStatus Status { get; set; } = WorkflowStatus.InProgress;
        public DateTime StartedAt { get; set; } = DateTime.UtcNow;
        public DateTime? CompletedAt { get; set; }
        public int CurrentStageNo { get; set; }
        public IReadOnlyCollection<ApprovalStageInstance> Stages  => _stages.AsReadOnly();

        public ApprovalWorkflowInstance() { }

        public ApprovalWorkflowInstance(Guid applicationId,ApplicationType applicationType,IEnumerable<ApprovalStageInstance> stages)
        {
            if (applicationId == Guid.Empty)
                throw new InvalidOperationException("Application is required.");
            var orderedStages = stages.OrderBy(x=>x.StageNo).ToList();
            if (!orderedStages.Any())
                throw new InvalidOperationException("At least one approval stage is required.");
            ApplicationId = applicationId;
            ApplicationType = applicationType;
            _stages = orderedStages;

            StartFirstStage();
        }

        private void StartFirstStage()
        {
            var firstStage = _stages.OrderBy(x=>x.StageNo).First();
            firstStage.MarkPending();
        }
        public ApprovalStageInstance GetCurrentStage()
        {
            return _stages.FirstOrDefault(x => x.Status == ApprovalStageStatus.Pending) 
                ?? throw new InvalidOperationException("There is no pending approval stage.");
        }
        public void ApproveCurrentStage(Guid approverId,string? remarks)
        {
            if (Status != WorkflowStatus.InProgress) 
                throw new InvalidOperationException("Only active workflows can be approved.");
            
            var currentStage = GetCurrentStage();

            currentStage.Approve(approverId, remarks);

            MoveToNextStageOrComplete();
        }
        public void RejectCurrentStage(Guid approverId,string? remarks)
        {
            if (Status != WorkflowStatus.InProgress)
                throw new InvalidOperationException("Only active workflows can be rejected.");

            var currentStage = GetCurrentStage();

            currentStage.Reject(approverId, remarks);

            Status = WorkflowStatus.Rejected;
            CompletedAt = DateTime.UtcNow;
        }

        public void Cancel()
        {
            if (Status != WorkflowStatus.InProgress)
                throw new InvalidOperationException("Only active workflows can be cancelled.");

            Status = WorkflowStatus.Canceled;
            CompletedAt = DateTime.UtcNow;
        }
        private void MoveToNextStageOrComplete()
        {
            var nextStage = _stages
                .Where(x => x.Status == ApprovalStageStatus.Waiting)
                .OrderBy(x => x.StageNo)
                .FirstOrDefault();
            if (nextStage == null)
            {
                Status = WorkflowStatus.Approved;
                CompletedAt = DateTime.UtcNow;
                return;
            }
            nextStage.MarkPending();
        }
    }
}
