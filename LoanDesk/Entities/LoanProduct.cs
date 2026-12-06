namespace LoanDesk.Entities;

public class LoanProduct
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public decimal InterestRate { get; set; }
    public decimal MinAmount { get; set; }
    public decimal MaxAmount { get; set; }
    public int MinTermMonths { get; set; }
    public int MaxTermMonths { get; set; }
    public bool IsActive { get; set; } = true;
}
