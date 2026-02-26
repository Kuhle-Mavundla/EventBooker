using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using EventBooker.Models;

namespace EventBooker.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<EventBooker.Models.Event> Event { get; set; } = default!;
        public DbSet<EventBooker.Models.Register> Register { get; set; } = default!;
    }
}
