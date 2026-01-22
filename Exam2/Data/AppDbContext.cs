using Microsoft.EntityFrameworkCore;

namespace Exam2.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }
    }
}
