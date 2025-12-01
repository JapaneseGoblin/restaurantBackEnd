using Microsoft.EntityFrameworkCore;

namespace Restaurant.Models
{
    public class RDbContext : DbContext
    {
        public RDbContext(DbContextOptions<RDbContext> options)
            : base(options)
        {
            
        }
        public DbSet<Reservation> Reservations { get; set; }
    }
}
