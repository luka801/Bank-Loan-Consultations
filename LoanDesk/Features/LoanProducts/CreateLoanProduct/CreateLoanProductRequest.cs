namespace LoanDesk.Features.LoanProducts.CreateLoanProduct;


public sealed record CreateLoanProductRequest(
    string Name = "",
    decimal InterestRate = 0,
    int TermMonths = 0,
    decimal MinAmount = 0,
    decimal MaxAmount = 0
);