namespace LoanDesk.Entities;

public class LoanOfficer
{
    public int Id { get; set; }
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string EmployeeCode { get; set; } = null!;
    public bool IsActive { get; set; } = true;
}
