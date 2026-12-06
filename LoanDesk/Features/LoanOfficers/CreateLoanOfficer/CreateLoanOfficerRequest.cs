namespace LoanDesk.Features.LoanOfficers.CreateLoanOfficer;

public sealed record CreateLoanOfficerRequest(
    string FirstName = "",
    string LastName = "",
    string Email = "",
    string PhoneNumber = "",
    string Specialization = ""
);