using Infoeduka.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace Infoeduka.Web.Data;

public class InfoedukaDbContext : DbContext
{
    public InfoedukaDbContext(DbContextOptions<InfoedukaDbContext> options)
        : base(options)
    {
    }

    public DbSet<Course> Courses => Set<Course>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var course = modelBuilder.Entity<Course>();

        course.ToTable("Course", "dbo");
        course.HasKey(item => item.Id);
        course.Property(item => item.Name)
            .IsRequired()
            .HasMaxLength(256);
    }
}