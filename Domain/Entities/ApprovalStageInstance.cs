using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class ApprovalStageInstance
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid WorkflowInstanceId { get; set; }
        public int StageNo { get; set; }
        public string StageName { get; set; } = string.Empty;
        public Guid ApproverId { get; set; }
        public ApprovalStageStatus Status { get; set; } = ApprovalStageStatus.Waiting;
        public DateTime? ApprovedAt { get; set; }
        public DateTime? RejectedAt { get; set; }
        public string? Remarks { get; set; }

        public ApprovalStageInstance() { }

        public ApprovalStageInstance(int stageNo, string stageName, Guid approverId)
        {
            if (stageNo <= 0)
                throw new InvalidOperationException("Stage number must be greater than zero.");
            if (string.IsNullOrWhiteSpace(stageName))
                throw new InvalidOperationException("Stage name is required.");
            if (approverId == Guid.Empty)
                throw new InvalidOperationException("Approver is required.");

            StageNo = stageNo;
            StageName = stageName;
            ApproverId = approverId;
        }
        public void MarkPending()
        {
            if (Status != ApprovalStageStatus.Waiting)
                throw new InvalidOperationException("Only waiting stages can become pending.");
            Status = ApprovalStageStatus.Pending;
        }
        public void Approve(Guid approverId, string? remarks = null)
        {
            if (Status != ApprovalStageStatus.Pending)
                throw new InvalidOperationException("Only pending stages can be approved.");
            if (approverId != ApproverId)
                throw new InvalidOperationException("Only the assigned approver can approve this stage.");
            Status = ApprovalStageStatus.Approved;
            ApprovedAt = DateTime.UtcNow;
            Remarks = remarks;
        }
        public void Reject(Guid approverId, string? remarks = null)
        {
            if (Status != ApprovalStageStatus.Pending)
                throw new InvalidOperationException("Only pending stages can be rejected.");
            if (approverId != ApproverId)
                throw new InvalidOperationException("Only the assigned approver can reject this stage.");
            Status = ApprovalStageStatus.Rejected;
            RejectedAt = DateTime.UtcNow;
            Remarks = remarks;
        }
        public void Skip(string? remarks)
        {
            if (Status != ApprovalStageStatus.Waiting)
                throw new InvalidOperationException("Only waiting stages can be skipped.");
            Status = ApprovalStageStatus.Skipped;
            Remarks = remarks;
        }
    }
}
