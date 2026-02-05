using Microsoft.AspNetCore.Identity;
using mogaERP.Domain.Enums.Permissions;

namespace mogaERP.Domain.Entities;

public class ApplicationUser : IdentityUser
{
    public string? Name { get; set; }
    public string? ProfilePictureUrl { get; set; }
    public bool IsActive { get; set; } = true;
    public UserRole Role { get; set; }

    public ICollection<UserPage> Pages { get; set; } = new List<UserPage>();
    public ICollection<UserFeature> Features { get; set; } = new List<UserFeature>();

}

public class UserPage
{
    public int Id { get; set; }

    public string UserId { get; set; }
    public ApplicationUser User { get; set; }

    public AppPage Page { get; set; }
}
public class UserFeature
{
    public int Id { get; set; }
    public string UserId { get; set; }
    public ApplicationUser User { get; set; } = default!;

    public AppFeature Feature { get; set; }
}