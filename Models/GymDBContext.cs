using Microsoft.EntityFrameworkCore;

namespace GYMCrud.Models
{
    public class GymDBContext : DbContext
    {
        public GymDBContext(DbContextOptions options) : base (options)
        {
            
        }
        public DbSet<Gym> Gyms { get; set; }
    }
}
