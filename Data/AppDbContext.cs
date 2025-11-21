using Microsoft.EntityFrameworkCore;
using Student_crud.Models;

namespace Student_crud.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }  
        public DbSet<Student> Students { get; set; }
    }
}

