namespace LoanDesk.Features.LoanOfficers.GetLoanOfficers;

public sealed record GetLoanOfficersResponse(
    int Id = 0,
    string FirstName = "",
    string LastName = "",
    string Email = "",
    string PhoneNumber = "",
    string Specialization = ""
);