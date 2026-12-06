namespace LoanDesk.Features.Clients.GetClientById;

public sealed record GetClientByIdResponse(
    int Id = 0,
    string FirstName = "",
    string LastName = "",
    string PersonalNumber = "",
    string Email = "",
    string PhoneNumber = "",
    DateOnly DateOfBirth = default
);