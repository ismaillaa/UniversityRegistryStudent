using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using UniversityStudentManagement.Models;
namespace UniversityStudentManagement.Data
{
    public class AppDbContext : IdentityDbContext<Users>
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

          public DbSet<UniversityStudent> UniversityStudents { get; set; }
    }
}
