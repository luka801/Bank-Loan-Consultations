namespace LoanDesk.DTOs.LoanProductDTOs;

public class UpdateLoanProductDto
{
    public string Name { get; set; } = null!;
    public decimal InterestRate { get; set; }
    public decimal MinAmount { get; set; }
    public decimal MaxAmount { get; set; }
    public int MinTermMonths { get; set; }
    public int MaxTermMonths { get; set; }
    public bool IsActive { get; set; }
}
