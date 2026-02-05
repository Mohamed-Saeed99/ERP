using mogaERP.Domain.Enums.Permissions;

namespace mogaERP.Domain.Contracts.HR.JobDepartment;

public class JobDepartmentRequest
{
    public string Name { get; set; }
    public string? Description { get; set; }
    public SystemDepartment SystemDepartment { get; set; }
    public string Status { get; set; } = "Active";
}
