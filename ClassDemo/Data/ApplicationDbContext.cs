using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ClassDemo.Models;

namespace ClassDemo.Data;

public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

public DbSet<ClassDemo.Models.Student> Student { get; set; } = default!;

public DbSet<ClassDemo.Models.Course> Course { get; set; } = default!;

public DbSet<ClassDemo.Models.CourseStudent> CourseStudent { get; set; } = default!;
}

