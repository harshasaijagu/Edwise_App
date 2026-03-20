using EdWise.Api.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EdWise.Api.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser, IdentityRole, string>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Course> Courses => Set<Course>();
    public DbSet<CourseOffering> CourseOfferings => Set<CourseOffering>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Course>(entity =>
        {
            entity.HasKey(c => c.CourseId);
            entity.Property(c => c.Title).IsRequired();
            entity.Property(c => c.Description).IsRequired();
            entity.Property(c => c.CreatedByUserId).IsRequired();
            entity.Property(c => c.CreatedAt).IsRequired();

            entity.HasOne(c => c.CreatedByUser)
                .WithMany()
                .HasForeignKey(c => c.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<CourseOffering>(entity =>
        {
            entity.HasKey(o => o.CourseOfferingId);
            entity.Property(o => o.Term).HasConversion<string>().IsRequired();
            entity.Property(o => o.Year).IsRequired();
            entity.Property(o => o.Capacity).IsRequired();
            entity.Property(o => o.StartsOn).IsRequired();
            entity.Property(o => o.EndsOn).IsRequired();
            entity.Property(o => o.IsEnrollmentOpen).IsRequired();

            entity.HasIndex(o => new { o.CourseId, o.Term, o.Year }).IsUnique();
            entity.HasIndex(o => new { o.Term, o.Year });

            entity.HasOne(o => o.Course)
                .WithMany(c => c.Offerings)
                .HasForeignKey(o => o.CourseId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Enrollment>(entity =>
        {
            entity.HasKey(e => e.EnrollmentId);
            entity.Property(e => e.UserId).IsRequired();
            entity.Property(e => e.EnrolledAt).IsRequired();
            entity.Property(e => e.Status).HasConversion<string>().IsRequired();

            entity.HasIndex(e => new { e.UserId, e.CourseOfferingId }).IsUnique();
            entity.HasIndex(e => new { e.Status, e.CourseOfferingId });

            entity.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.CourseOffering)
                .WithMany(o => o.Enrollments)
                .HasForeignKey(e => e.CourseOfferingId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
