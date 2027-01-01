using Microsoft.AspNetCore.Identity;

namespace Infoeduka.Web.Models;

public class ApplicationUser : IdentityUser
{
    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public bool MustChangePassword { get; set; }
}