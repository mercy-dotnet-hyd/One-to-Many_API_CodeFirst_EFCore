using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace One_to_Many_API_CodeFirst_EFCore.Models
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
           : base(options)
        {
        }

        public DbSet<Department> Departments { get; set; }
        public DbSet<Employee> Employees { get; set; }

    }
}
