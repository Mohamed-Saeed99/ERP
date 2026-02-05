using Microsoft.AspNetCore.Http;

namespace mogaERP.Domain.Contracts.HR.Staff;

public class StaffRequest
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Code { get; set; } // كود البصمه                                 
    public string PhoneNumber { get; set; } = string.Empty;
    public DateTime? HireDate { get; set; }
    public string Status { get; set; } = "Active";
    public string? NationalId { get; set; }
    public DateOnly BirthDate { get; set; }
    public string MaritalStatus { get; set; }
    public string? Address { get; set; }
    public string Gender { get; set; }
    public string? Notes { get; set; }
    public List<IFormFile> Files { get; set; } = [];
    public bool IsAuthorized { get; set; }
    public string? UserName { get; set; }
    public string? Password { get; set; }

    public int? JobTitleId { get; set; }
    public string JobType { get; set; }
    public int JobDepartmentId { get; set; }

    public int? BranchId { get; set; }
    public decimal BasicSalary { get; set; }
    public int Tax { get; set; }
    public int Insurance { get; set; }
    public int? AnnualDays { get; set; }

    public int? Rate { get; set; }
    public DateTime? ResignationDate { get; set; }

    public IFormFile? Avatar { get; set; }

    public string? VisaCode { get; set; }
    public decimal Allowances { get; set; } // البدلات
                                            //public decimal Rewards { get; set; } // المكافأت
    public string Role { get; set; } // Manager | Employee

}

public class UserLookupResponse
{
    public string UserId { get; set; } = default!;
    public string FullName { get; set; } = default!;
    public string DepartmentName { get; set; } = default!;
}
