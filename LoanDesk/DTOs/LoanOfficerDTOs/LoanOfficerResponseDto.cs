namespace LoanDesk.DTOs.LoanOfficerDTOs;

public class LoanOfficerResponseDto
{
    public int Id { get; set; }
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string EmployeeCode { get; set; } = null!;
    public bool IsActive { get; set; }
}
