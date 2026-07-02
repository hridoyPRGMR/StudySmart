using System;

namespace StudySmart.Models;

public sealed class Topic
{
    public int Id { get; set; }
    public int SubjectId { get; set; }
    public Subject? Subject { get; set; }
    public int? SourceNoteId { get; set; }
    public Note? SourceNote { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public double MasteryScore { get; set; }
    public double EaseFactor { get; set; } = 2.5;
    public int IntervalDays { get; set; } = 1;
    public DateTime NextReviewDate { get; set; } = DateTime.UtcNow.AddDays(1);
    public int ReviewCount { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
