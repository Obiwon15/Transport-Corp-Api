using LME.Core.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace LME.IdentityServer.Data
{
    public class IdentityServerDbContext : IdentityDbContext<User, Role, int>
    {
        public IdentityServerDbContext(DbContextOptions<IdentityServerDbContext> options) : base(options)
        {
        }
    }
}