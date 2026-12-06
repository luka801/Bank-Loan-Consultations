namespace LoanDesk.Features.Clients.GetClients;

public sealed record GetClientsResponse(
    int Id = 0,
    string FirstName = "",
    string LastName = "",
    string PersonalNumber = "",
    string Email = "",
    string PhoneNumber = "",
    DateOnly DateOfBirth = default
);