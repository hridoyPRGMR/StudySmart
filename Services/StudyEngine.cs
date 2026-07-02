using System;
using System.Collections.Generic;
using System.Linq;
using StudySmart.Data;
using StudySmart.Models;

namespace StudySmart.Services;

public sealed class StudyEngine
{
    private readonly StudyRepository _repository;
    private readonly MasteryTracker _tracker;
    private readonly ScheduleGenerator _generator;

    public StudyEngine()
    {
        _repository = new StudyRepository();
        _tracker = new MasteryTracker();
        _generator = new ScheduleGenerator();
    }

    public IReadOnlyList<Subject> GetSubjects() => _repository.GetSubjects();

    public Subject AddSubject(Subject subject) => _repository.AddSubject(subject);

    public IReadOnlyList<Topic> GetTopics(int subjectId) => _repository.GetTopics(subjectId);

    public Topic AddTopic(Topic topic) => _repository.AddTopic(topic);

    public Note AddNote(Note note) => _repository.AddNote(note);

    public IReadOnlyList<Note> GetNotes(int subjectId) => _repository.GetNotes(subjectId);

    public IReadOnlyList<Topic> ExtractTopicsFromNotes(int subjectId)
    {
        var notes = _repository.GetNotes(subjectId);
        var existingTopicNames = new HashSet<string>(_repository.GetTopics(subjectId).Select(topic => topic.Name), StringComparer.OrdinalIgnoreCase);
        var newTopics = new List<Topic>();

        foreach (var note in notes)
        {
            foreach (var candidate in ParseTopicCandidates(note.Content))
            {
                if (existingTopicNames.Contains(candidate))
                {
                    continue;
                }

                existingTopicNames.Add(candidate);
                var topic = new Topic
                {
                    SubjectId = subjectId,
                    SourceNoteId = note.Id,
                    Name = candidate,
                    Summary = note.Content.Length > 180 ? note.Content[..180].Trim() + "..." : note.Content.Trim(),
                    NextReviewDate = DateTime.UtcNow.AddDays(1),
                    MasteryScore = 0.25,
                    EaseFactor = 2.5,
                };

                newTopics.Add(_repository.AddTopic(topic));
            }
        }

        return newTopics;
    }

    public IReadOnlyList<ReadinessSnapshot> GetReadinessSnapshots(int subjectId) => _repository.GetReadinessSnapshots(subjectId);

    public Topic ReviewTopic(Topic topic, bool wasCorrect)
    {
        var updated = _tracker.UpdateSchedule(topic, wasCorrect);
        return _repository.UpdateTopic(updated);
    }

    public IReadOnlyList<StudyPlanItem> GeneratePlan(int subjectId, DateTime startDate)
    {
        var subjects = _repository.GetSubjects();
        var subject = subjects.FirstOrDefault(s => s.Id == subjectId) ?? throw new InvalidOperationException("Subject not found");
        var topics = _repository.GetTopics(subjectId);
        return _generator.GenerateStudyPlan(subject, topics, startDate);
    }

    public ReadinessSnapshot CaptureReadiness(int subjectId)
    {
        var topics = _repository.GetTopics(subjectId);
        if (topics.Count == 0)
        {
            return new ReadinessSnapshot
            {
                SubjectId = subjectId,
                Score = 0,
                Comment = "No topic data yet.",
                SnapshotDate = DateTime.UtcNow,
            };
        }

        var total = 0.0;
        foreach (var topic in topics)
        {
            total += _tracker.CalculateReadinessScore(topic);
        }

        var score = Math.Round(total / topics.Count, 2);
        var snapshot = new ReadinessSnapshot
        {
            SubjectId = subjectId,
            Score = score,
            Comment = score < 0.5 ? "Focus on weak topics first." : "Your topics are trending in the right direction.",
            SnapshotDate = DateTime.UtcNow,
        };

        return _repository.AddReadinessSnapshot(snapshot);
    }

    private static IEnumerable<string> ParseTopicCandidates(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            yield break;
        }

        var rawLines = content.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
        foreach (var rawLine in rawLines)
        {
            var trimmed = rawLine.Trim();
            if (trimmed.Length < 10)
            {
                continue;
            }

            var sentences = trimmed.Split(new[] { '.', ';', ':' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var sentence in sentences)
            {
                var candidate = CreateTopicName(sentence.Trim());
                if (!string.IsNullOrWhiteSpace(candidate))
                {
                    yield return candidate;
                }
            }
        }
    }

    private static string CreateTopicName(string text)
    {
        var words = text.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
        if (words.Length == 0)
        {
            return string.Empty;
        }

        var maxWords = Math.Min(5, words.Length);
        return string.Join(' ', words[..maxWords]).Trim();
    }
}
