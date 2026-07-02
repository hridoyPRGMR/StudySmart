using System;
using System.Collections.Generic;
using System.Linq;
using StudySmart.Models;

namespace StudySmart.Services;

public sealed class ScheduleGenerator
{
    public IReadOnlyList<StudyPlanItem> GenerateStudyPlan(Subject subject, IReadOnlyList<Topic> topics, DateTime startDate)
    {
        var daysUntilExam = Math.Max(1, (subject.ExamDate.Date - startDate.Date).Days);
        var dailyCapacity = 2;
        var planItems = new List<StudyPlanItem>();

        var sortedTopics = topics.OrderBy(topic => topic.MasteryScore).ThenBy(topic => topic.NextReviewDate).ToList();

        for (var dayIndex = 0; dayIndex < daysUntilExam; dayIndex++)
        {
            var plannedDate = startDate.Date.AddDays(dayIndex);
            var topicsForDay = sortedTopics
                .Where(topic => topic.NextReviewDate.Date <= plannedDate)
                .Take(dailyCapacity)
                .ToList();

            if (!topicsForDay.Any())
            {
                var fallback = sortedTopics.Skip(dayIndex % sortedTopics.Count).FirstOrDefault();
                if (fallback is not null)
                {
                    topicsForDay.Add(fallback);
                }
            }

            foreach (var topic in topicsForDay)
            {
                planItems.Add(new StudyPlanItem
                {
                    SubjectId = subject.Id,
                    TopicId = topic.Id,
                    TopicName = topic.Name,
                    PlannedDate = plannedDate,
                    DurationMinutes = 15,
                    Notes = topic.Summary,
                });
            }
        }

        return planItems.OrderBy(item => item.PlannedDate).ThenBy(item => item.TopicName).ToList();
    }
}
