using Microsoft.AspNetCore.Identity;
using mogaERP.Domain.Enums.Permissions;

namespace mogaERP.Domain.Entities;
public class ApplicationUser : IdentityUser
{
    public string? Name { get; set; }
    public string? ProfilePictureUrl { get; set; }
    public bool IsActive { get; set; } = true;

    public UserRole Role { get; set; }
}
