using FitnesProject.Models;
using Microsoft.EntityFrameworkCore;

namespace FitnesProject.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        
          public DbSet<Trainer>  Trainers { get; set; }
          public DbSet<Role>  Roles { get; set; }
            
        
    }
}
