using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Enums
{
    public enum ApprovalStageStatus
    {
        Waiting = 0,
        Pending = 1,
        Approved = 2,
        Rejected = 3,
        Skipped = 4
    }
}
