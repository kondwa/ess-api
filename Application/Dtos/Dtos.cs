namespace Application.Dtos;

public record CreateTravelApplicationRequest(
    Guid EmployeeId,
    string Destination,
    string Purpose,
    DateTime DepartureDate,
    DateTime ReturnDate
);

public record CreateLoanApplicationRequest(
    Guid EmployeeId,
    decimal Amount,
    int RepaymentMonths
);

public record ApprovalDecisionRequest(
    Guid ApproverId,
    string? Remarks
);