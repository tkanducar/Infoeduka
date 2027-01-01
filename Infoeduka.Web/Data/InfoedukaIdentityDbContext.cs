using Infoeduka.Web.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Infoeduka.Web.Data;

public class InfoedukaIdentityDbContext : IdentityDbContext<ApplicationUser>
{
    public InfoedukaIdentityDbContext(
        DbContextOptions<InfoedukaIdentityDbContext> options)
        : base(options)
    {
    }
}