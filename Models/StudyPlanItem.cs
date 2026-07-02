using System;

namespace StudySmart.Models;

public sealed class StudyPlanItem
{
    public int TopicId { get; set; }
    public int SubjectId { get; set; }
    public string TopicName { get; set; } = string.Empty;
    public DateTime PlannedDate { get; set; }
    public int DurationMinutes { get; set; }
    public string Notes { get; set; } = string.Empty;
}
