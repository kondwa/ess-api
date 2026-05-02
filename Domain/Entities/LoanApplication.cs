using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class LoanApplication
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public Guid EmployeeId { get; private set; }

        public decimal Amount { get; private set; }
        public int RepaymentMonths { get; private set; }

        public ApplicationStatus Status { get; private set; } = ApplicationStatus.Draft;
        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

        private LoanApplication() { }

        public LoanApplication(Guid employeeId, decimal amount, int repaymentMonths)
        {
            if (employeeId == Guid.Empty)
                throw new InvalidOperationException("Employee is required.");

            if (amount <= 0)
                throw new InvalidOperationException("Loan amount must be greater than zero.");

            if (repaymentMonths <= 0)
                throw new InvalidOperationException("Repayment period must be greater than zero.");

            EmployeeId = employeeId;
            Amount = amount;
            RepaymentMonths = repaymentMonths;
        }

        public void Submit()
        {
            if (Status != ApplicationStatus.Draft)
                throw new InvalidOperationException("Only draft loan applications can be submitted.");

            Status = ApplicationStatus.InApproval;
        }

        public void MarkAsApproved()
        {
            if (Status != ApplicationStatus.InApproval)
                throw new InvalidOperationException("Only loan applications in approval can be approved.");

            Status = ApplicationStatus.Approved;
        }

        public void MarkAsRejected()
        {
            if (Status != ApplicationStatus.InApproval)
                throw new InvalidOperationException("Only loan applications in approval can be rejected.");

            Status = ApplicationStatus.Rejected;
        }

        public void Cancel()
        {
            if (Status == ApplicationStatus.Approved)
                throw new InvalidOperationException("Approved loan applications cannot be cancelled.");

            Status = ApplicationStatus.Cancelled;
        }
    }
}
