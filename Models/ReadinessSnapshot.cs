using System;

namespace StudySmart.Models;

public sealed class ReadinessSnapshot
{
    public int Id { get; set; }
    public int SubjectId { get; set; }
    public Subject? Subject { get; set; }
    public double Score { get; set; }
    public string Comment { get; set; } = string.Empty;
    public DateTime SnapshotDate { get; set; } = DateTime.UtcNow;
}
