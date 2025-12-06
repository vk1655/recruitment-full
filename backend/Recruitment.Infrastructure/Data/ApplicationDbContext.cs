using Microsoft.EntityFrameworkCore;
using Recruitment.Core.Entities;

namespace Recruitment.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Job> Jobs { get; set; }
    public DbSet<JobCredential> JobCredentials { get; set; }
    public DbSet<Candidate> Candidates { get; set; }
    public DbSet<InterviewSession> InterviewSessions { get; set; }
    public DbSet<Conversation> Conversations { get; set; }
    public DbSet<Metric> Metrics { get; set; }
    public DbSet<VideoRecording> VideoRecordings { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure User
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
            entity.Property(e => e.PasswordHash).IsRequired();
            entity.HasIndex(e => e.Email).IsUnique();
        });

        // Configure Job
        modelBuilder.Entity<Job>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(255);
            entity.Property(e => e.JobSpec).IsRequired().HasColumnType("TEXT");
            entity.HasOne(e => e.User)
                .WithMany(u => u.Jobs)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure JobCredential
        modelBuilder.Entity<JobCredential>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Username).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Password).IsRequired().HasMaxLength(100);
            entity.HasOne(e => e.Job)
                .WithMany(j => j.JobCredentials)
                .HasForeignKey(e => e.JobId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => new { e.Username, e.Password }).IsUnique();
        });

        // Configure Candidate
        modelBuilder.Entity<Candidate>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.JobCredential)
                .WithOne(jc => jc.Candidate)
                .HasForeignKey<Candidate>(e => e.JobCredentialId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure InterviewSession
        modelBuilder.Entity<InterviewSession>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Status)
                .HasConversion<int>();
            entity.HasOne(e => e.Candidate)
                .WithMany(c => c.InterviewSessions)
                .HasForeignKey(e => e.CandidateId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Job)
                .WithMany(j => j.InterviewSessions)
                .HasForeignKey(e => e.JobId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure Conversation
        modelBuilder.Entity<Conversation>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Content).IsRequired().HasColumnType("TEXT");
            entity.Property(e => e.Role)
                .HasConversion<int>();
            entity.HasOne(e => e.Session)
                .WithMany(s => s.Conversations)
                .HasForeignKey(e => e.SessionId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure Metric
        modelBuilder.Entity<Metric>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Interest).HasPrecision(5, 2);
            entity.Property(e => e.Talent).HasPrecision(5, 2);
            entity.Property(e => e.PreviousHistory).HasPrecision(5, 2);
            entity.Property(e => e.JobFit).HasPrecision(5, 2);
            entity.Property(e => e.HRFit).HasPrecision(5, 2);
            entity.HasOne(e => e.Session)
                .WithOne(s => s.Metric)
                .HasForeignKey<Metric>(e => e.SessionId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure VideoRecording
        modelBuilder.Entity<VideoRecording>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FilePath).IsRequired().HasMaxLength(500);
            entity.HasOne(e => e.Session)
                .WithOne(s => s.VideoRecording)
                .HasForeignKey<VideoRecording>(e => e.SessionId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}

