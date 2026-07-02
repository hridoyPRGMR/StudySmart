using Microsoft.EntityFrameworkCore;
using StudySmart.Helpers;
using StudySmart.Models;

namespace StudySmart.Data;

public sealed class StudySmartDbContext : DbContext
{
    public DbSet<StudyTask> StudyTasks { get; set; } = null!;
    public DbSet<Subject> Subjects { get; set; } = null!;
    public DbSet<Note> Notes { get; set; } = null!;
    public DbSet<Topic> Topics { get; set; } = null!;
    public DbSet<QuizAttempt> QuizAttempts { get; set; } = null!;
    public DbSet<StudySession> StudySessions { get; set; } = null!;
    public DbSet<ReadinessSnapshot> ReadinessSnapshots { get; set; } = null!;

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        var databasePath = DatabasePathProvider.GetDatabasePath();
        options.UseSqlite($"Data Source={databasePath}");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<StudyTask>(entity =>
        {
            entity.HasKey(task => task.Id);
            entity.Property(task => task.Title).IsRequired();
            entity.Property(task => task.DurationMinutes).HasDefaultValue(0);
        });

        modelBuilder.Entity<Subject>(entity =>
        {
            entity.HasKey(subject => subject.Id);
            entity.Property(subject => subject.Name).IsRequired();
            entity.HasMany(subject => subject.Notes).WithOne(note => note.Subject).HasForeignKey(note => note.SubjectId).OnDelete(DeleteBehavior.Cascade);
            entity.HasMany(subject => subject.Topics).WithOne(topic => topic.Subject).HasForeignKey(topic => topic.SubjectId).OnDelete(DeleteBehavior.Cascade);
            entity.HasMany(subject => subject.StudySessions).WithOne(session => session.Subject).HasForeignKey(session => session.SubjectId).OnDelete(DeleteBehavior.Cascade);
            entity.HasMany(subject => subject.ReadinessSnapshots).WithOne(snapshot => snapshot.Subject).HasForeignKey(snapshot => snapshot.SubjectId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Note>(entity =>
        {
            entity.HasKey(note => note.Id);
            entity.Property(note => note.Content).IsRequired();
        });

        modelBuilder.Entity<Topic>(entity =>
        {
            entity.HasKey(topic => topic.Id);
            entity.Property(topic => topic.Name).IsRequired();
            entity.HasOne(topic => topic.SourceNote).WithMany().HasForeignKey(topic => topic.SourceNoteId).OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<QuizAttempt>(entity =>
        {
            entity.HasKey(attempt => attempt.Id);
            entity.Property(attempt => attempt.Question).IsRequired();
            entity.Property(attempt => attempt.Answer).IsRequired();
            entity.HasOne(attempt => attempt.Topic).WithMany().HasForeignKey(attempt => attempt.TopicId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<StudySession>(entity =>
        {
            entity.HasKey(session => session.Id);
            entity.HasOne(session => session.Subject).WithMany(subject => subject.StudySessions).HasForeignKey(session => session.SubjectId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ReadinessSnapshot>(entity =>
        {
            entity.HasKey(snapshot => snapshot.Id);
            entity.HasOne(snapshot => snapshot.Subject).WithMany(subject => subject.ReadinessSnapshots).HasForeignKey(snapshot => snapshot.SubjectId).OnDelete(DeleteBehavior.Cascade);
        });

        base.OnModelCreating(modelBuilder);
    }
}
