namespace LoanDesk.Features.LoanProducts.GetLoanProductById;


public sealed record GetLoanProductByIdResponse(
    int Id = 0,
    string Name = "",
    decimal InterestRate = 0,
    int TermMonths = 0,
    decimal MinAmount = 0,
    decimal MaxAmount = 0
);