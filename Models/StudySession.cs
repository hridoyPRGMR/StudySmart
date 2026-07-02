using System;

namespace StudySmart.Models;

public sealed class StudySession
{
    public int Id { get; set; }
    public int SubjectId { get; set; }
    public Subject? Subject { get; set; }
    public DateTime SessionDate { get; set; } = DateTime.UtcNow;
    public int DurationMinutes { get; set; }
    public string Notes { get; set; } = string.Empty;
}
