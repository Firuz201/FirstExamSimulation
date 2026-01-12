using Microsoft.EntityFrameworkCore;

namespace FirstExamSimulation.Contexts
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

  
    }
}
