namespace LoanDesk.Features.LoanOfficers.UpdateLoanOfficer;

public sealed record UpdateLoanOfficerRequest(
    string FirstName,
    string LastName,
    string Email,
    string PhoneNumber,
    string Specialization
);