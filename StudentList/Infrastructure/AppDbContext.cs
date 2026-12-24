using Microsoft.EntityFrameworkCore;
using StudentList.Domain.Entity;

namespace StudentList.Infrastructure
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }
        public DbSet<stud> Students { get; set; }



    }
}
