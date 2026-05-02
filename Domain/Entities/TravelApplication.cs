using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class TravelApplication
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public Guid EmployeeId { get; private set; }

        public string Destination { get; private set; } = string.Empty;
        public string Purpose { get; private set; } = string.Empty;

        public DateTime DepartureDate { get; private set; }
        public DateTime ReturnDate { get; private set; }

        public ApplicationStatus Status { get; private set; } = ApplicationStatus.Draft;
        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

        private TravelApplication() { }

        public TravelApplication(
            Guid employeeId,
            string destination,
            string purpose,
            DateTime departureDate,
            DateTime returnDate)
        {
            if (employeeId == Guid.Empty)
                throw new InvalidOperationException("Employee is required.");

            if (string.IsNullOrWhiteSpace(destination))
                throw new InvalidOperationException("Destination is required.");

            if (string.IsNullOrWhiteSpace(purpose))
                throw new InvalidOperationException("Purpose is required.");

            if (returnDate < departureDate)
                throw new InvalidOperationException("Return date cannot be earlier than departure date.");

            EmployeeId = employeeId;
            Destination = destination;
            Purpose = purpose;
            DepartureDate = departureDate;
            ReturnDate = returnDate;
        }

        public void Submit()
        {
            if (Status != ApplicationStatus.Draft)
                throw new InvalidOperationException("Only draft travel applications can be submitted.");

            Status = ApplicationStatus.InApproval;
        }

        public void MarkAsApproved()
        {
            if (Status != ApplicationStatus.InApproval)
                throw new InvalidOperationException("Only travel applications in approval can be approved.");
            Status = ApplicationStatus.Approved;
        }

        public void MarkAsRejected()
        {
            if (Status != ApplicationStatus.InApproval)
                throw new InvalidOperationException("Only travel applications in approval can be rejected.");

            Status = ApplicationStatus.Rejected;
        }

        public void Cancel()
        {
            if (Status == ApplicationStatus.Approved)
                throw new InvalidOperationException("Approved travel applications cannot be cancelled.");

            Status = ApplicationStatus.Cancelled;
        }
    }
}
