using System;
using StudySmart.Models;

namespace StudySmart.Services;

public sealed class MasteryTracker
{
    public Topic UpdateSchedule(Topic topic, bool wasCorrect)
    {
        if (topic is null)
        {
            throw new ArgumentNullException(nameof(topic));
        }

        if (wasCorrect)
        {
            topic.IntervalDays = Math.Max(1, (int)Math.Round(topic.IntervalDays * topic.EaseFactor));
            topic.MasteryScore = Math.Min(1.0, topic.MasteryScore + 0.1);
            topic.EaseFactor = Math.Min(2.5, topic.EaseFactor + 0.1);
        }
        else
        {
            topic.IntervalDays = 1;
            topic.MasteryScore = Math.Max(0.0, topic.MasteryScore - 0.15);
            topic.EaseFactor = Math.Max(1.3, topic.EaseFactor - 0.2);
        }

        topic.ReviewCount += 1;
        topic.NextReviewDate = DateTime.UtcNow.Date.AddDays(topic.IntervalDays);
        return topic;
    }

    public double CalculateReadinessScore(Topic topic)
    {
        if (topic is null)
        {
            throw new ArgumentNullException(nameof(topic));
        }

        return Math.Round((topic.MasteryScore * 0.7) + (topic.EaseFactor / 2.5 * 0.3), 2);
    }
}
