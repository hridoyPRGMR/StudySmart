using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using StudySmart.Data;
using StudySmart.Models;

namespace StudySmart.Controllers;

public sealed class StudyTaskController
{
    public StudyTaskController()
    {
        Helpers.DatabasePathProvider.EnsureDatabaseCreated();
    }

    public IReadOnlyList<StudyTask> GetAllTasks()
    {
        using var db = new StudySmartDbContext();
        return db.StudyTasks
            .AsNoTracking()
            .OrderBy(task => task.Id)
            .ToList();
    }

    public StudyTask AddTask(StudyTask task)
    {
        using var db = new StudySmartDbContext();
        db.StudyTasks.Add(task);
        db.SaveChanges();
        return task;
    }

    public void UpdateTask(StudyTask task)
    {
        using var db = new StudySmartDbContext();
        db.StudyTasks.Update(task);
        db.SaveChanges();
    }

    public void ToggleComplete(StudyTask task)
    {
        if (task is null)
        {
            return;
        }

        task.IsCompleted = !task.IsCompleted;
        UpdateTask(task);
    }
}
