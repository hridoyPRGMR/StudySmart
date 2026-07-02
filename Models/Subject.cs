using System;
using System.Collections.Generic;

namespace StudySmart.Models;

public sealed class Subject
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime ExamDate { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<Note> Notes { get; set; } = new List<Note>();
    public ICollection<Topic> Topics { get; set; } = new List<Topic>();
    public ICollection<StudySession> StudySessions { get; set; } = new List<StudySession>();
    public ICollection<ReadinessSnapshot> ReadinessSnapshots { get; set; } = new List<ReadinessSnapshot>();
}
