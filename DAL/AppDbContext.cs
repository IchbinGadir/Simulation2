using Microsoft.EntityFrameworkCore;
using simulation2.Models;

namespace simulation2.DAL
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Workers> Workers { get; set; }
    }
}
