namespace LoanDesk.Features.Clients.UpdateClient;

public sealed record UpdateClientRequest(
    string FirstName = "",
    string LastName = "",
    string PersonalNumber = "",
    string Email = "",
    string PhoneNumber = "",
    DateOnly DateOfBirth = default
);