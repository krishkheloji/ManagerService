
using api_microservices_manager.Models;
using Microsoft.EntityFrameworkCore;

namespace api_microservices_manager.Data
{
    public class AppDBContext : DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
        {

        }

        public DbSet<Manager> managers { get; set; }
    }
}
