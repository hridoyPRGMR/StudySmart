using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using StudySmart.Helpers;
using StudySmart.Models;

namespace StudySmart.Data;

public sealed class StudyRepository
{
    public StudyRepository()
    {
        using var db = new StudySmartDbContext();
        db.Database.EnsureCreated();

        if (!TableExists(db, "Subjects"))
        {
            db.Dispose();
            var databasePath = DatabasePathProvider.GetDatabasePath();
            if (File.Exists(databasePath))
            {
                try
                {
                    File.Delete(databasePath);
                }
                catch (IOException)
                {
                    // If the file is locked, fall back to EF deletion.
                }
            }

            using var recreateDb = new StudySmartDbContext();
            recreateDb.Database.EnsureDeleted();
            recreateDb.Database.EnsureCreated();
        }
    }

    private static bool TableExists(StudySmartDbContext db, string tableName)
    {
        using var connection = db.Database.GetDbConnection();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = $"SELECT 1 FROM sqlite_master WHERE type='table' AND name='{tableName}';";
        var result = command.ExecuteScalar();
        connection.Close();
        return result != null;
    }

    public IReadOnlyList<Subject> GetSubjects()
    {
        using var db = new StudySmartDbContext();
        return db.Subjects.AsNoTracking().OrderBy(subject => subject.ExamDate).ToList();
    }

    public Subject AddSubject(Subject subject)
    {
        using var db = new StudySmartDbContext();
        db.Subjects.Add(subject);
        db.SaveChanges();
        return subject;
    }

    public IReadOnlyList<Note> GetNotes(int subjectId)
    {
        using var db = new StudySmartDbContext();
        return db.Notes.AsNoTracking().Where(note => note.SubjectId == subjectId).OrderBy(note => note.CreatedAt).ToList();
    }

    public Note AddNote(Note note)
    {
        using var db = new StudySmartDbContext();
        db.Notes.Add(note);
        db.SaveChanges();
        return note;
    }

    public IReadOnlyList<Topic> GetTopics(int subjectId)
    {
        using var db = new StudySmartDbContext();
        return db.Topics.AsNoTracking().Where(topic => topic.SubjectId == subjectId).ToList();
    }

    public Topic AddTopic(Topic topic)
    {
        using var db = new StudySmartDbContext();
        db.Topics.Add(topic);
        db.SaveChanges();
        return topic;
    }

    public Topic UpdateTopic(Topic topic)
    {
        using var db = new StudySmartDbContext();
        db.Topics.Update(topic);
        db.SaveChanges();
        return topic;
    }

    public IReadOnlyList<QuizAttempt> GetQuizAttempts(int topicId)
    {
        using var db = new StudySmartDbContext();
        return db.QuizAttempts.AsNoTracking().Where(attempt => attempt.TopicId == topicId).OrderBy(attempt => attempt.AttemptedAt).ToList();
    }

    public QuizAttempt AddQuizAttempt(QuizAttempt quizAttempt)
    {
        using var db = new StudySmartDbContext();
        db.QuizAttempts.Add(quizAttempt);
        db.SaveChanges();
        return quizAttempt;
    }

    public IReadOnlyList<StudySession> GetStudySessions(int subjectId)
    {
        using var db = new StudySmartDbContext();
        return db.StudySessions.AsNoTracking().Where(session => session.SubjectId == subjectId).OrderByDescending(session => session.SessionDate).ToList();
    }

    public StudySession AddStudySession(StudySession session)
    {
        using var db = new StudySmartDbContext();
        db.StudySessions.Add(session);
        db.SaveChanges();
        return session;
    }

    public IReadOnlyList<ReadinessSnapshot> GetReadinessSnapshots(int subjectId)
    {
        using var db = new StudySmartDbContext();
        return db.ReadinessSnapshots.AsNoTracking().Where(snapshot => snapshot.SubjectId == subjectId).OrderBy(snapshot => snapshot.SnapshotDate).ToList();
    }

    public ReadinessSnapshot AddReadinessSnapshot(ReadinessSnapshot snapshot)
    {
        using var db = new StudySmartDbContext();
        db.ReadinessSnapshots.Add(snapshot);
        db.SaveChanges();
        return snapshot;
    }
}
