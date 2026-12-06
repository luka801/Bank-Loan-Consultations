namespace LoanDesk.Features.Clients.CreateClient;


public sealed record CreateClientRequest(
    string FirstName = "",
    string LastName = "",
    string PersonalNumber = "",
    string Email = "",
    string PhoneNumber = "",
    DateOnly DateOfBirth = default
);