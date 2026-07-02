using System;

namespace StudySmart.Models;

public sealed class QuizAttempt
{
    public int Id { get; set; }
    public int TopicId { get; set; }
    public Topic? Topic { get; set; }
    public string Question { get; set; } = string.Empty;
    public string Answer { get; set; } = string.Empty;
    public bool WasCorrect { get; set; }
    public DateTime AttemptedAt { get; set; } = DateTime.UtcNow;
}
