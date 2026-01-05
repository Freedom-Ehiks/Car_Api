using Car_Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Car_Api.DataContext
{
    public class AppDbContext : DbContext
    {
        public AppDbContext (DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Cars> Cars { get; set; }
    }
}
