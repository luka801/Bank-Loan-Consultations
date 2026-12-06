namespace LoanDesk.Features.LoanProducts.UpdateLoanProduct;


public sealed record UpdateLoanProductRequest(
    string Name = "",
    decimal InterestRate = 0,
    int TermMonths = 0,
    decimal MinAmount = 0,
    decimal MaxAmount = 0
);