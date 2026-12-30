
using Microsoft.EntityFrameworkCore;
using Submission.Api.Models;

namespace Submission.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Student> Students => Set<Student>();

    public DbSet<Assignment> Assignments => Set<Assignment>();

    public DbSet<global::Submission.Api.Models.Submission> Submissions
    => Set<global::Submission.Api.Models.Submission>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Student
        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(s => s.Id);

            entity.Property(s => s.StudentCode)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasIndex(s => s.StudentCode)
                .IsUnique();

            entity.Property(s => s.FullName)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(s => s.Email)
                .IsRequired()
                .HasMaxLength(150);
        });

        // Assignment
        modelBuilder.Entity<Assignment>(entity =>
        {
            entity.HasKey(a => a.Id);

            entity.Property(a => a.Title)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(a => a.Description)
                .HasMaxLength(2000);
        });

        // Submission
        modelBuilder.Entity<global::Submission.Api.Models.Submission>(entity =>
        {
            entity.HasKey(s => s.Id);

            entity.Property(s => s.Content)
                .IsRequired();

            entity.Property(s => s.Score)
                .HasPrecision(5, 2);

            entity.Property(s => s.Feedback)
                .HasMaxLength(2000);

            entity.Property(s => s.CorrelationId)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(s => s.Status)
                .HasConversion<string>()
                .HasMaxLength(30);

            entity.HasOne(s => s.Student)
                .WithMany(s => s.Submissions)
                .HasForeignKey(s => s.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(s => s.Assignment)
                .WithMany(a => a.Submissions)
                .HasForeignKey(s => s.AssignmentId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
