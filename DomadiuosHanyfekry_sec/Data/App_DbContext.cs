using DomadiuosHanyfekry_sec.Models;
using Microsoft.EntityFrameworkCore;

namespace DomadiuosHanyfekry_sec.Data
{
    public class App_DbContext : DbContext
    {
        public App_DbContext(DbContextOptions<App_DbContext>options) :base(options)
        {
            
        }
        public DbSet<Course>  courses { get; set; }

        public DbSet<Student>  students { get; set; }
    }
}
