namespace LoanDesk.Features.LoanOfficers.GetLoanOfficerById;

public sealed record GetLoanOfficerByIdResponse(
    int Id = 0,
    string FirstName = "",
    string LastName = "",
    string Email = "",
    string PhoneNumber = "",
    string Specialization = ""
);