using AspTest.Models;
using Microsoft.EntityFrameworkCore;
namespace AspTest.Data
{
    public class ApplicationDBcontext : DbContext
    {
        public ApplicationDBcontext(DbContextOptions<ApplicationDBcontext> options) : base(options)
        {

        }
        public DbSet<Students> Student { get; set; }
        
    }
}
