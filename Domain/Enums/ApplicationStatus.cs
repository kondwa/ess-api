using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Enums
{
    public enum ApplicationStatus
    {
        Draft = 0,
        Submitted = 1,
        InApproval = 2,
        Approved = 3,
        Rejected = 4,
        Cancelled = 5
    }
}
