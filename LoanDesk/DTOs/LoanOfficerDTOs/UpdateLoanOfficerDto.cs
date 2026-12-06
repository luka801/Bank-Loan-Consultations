namespace LoanDesk.DTOs.LoanOfficerDTOs;

public class UpdateLoanOfficerDto
{
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string EmployeeCode { get; set; } = null!;
    public bool IsActive { get; set; }
}
