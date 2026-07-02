using System;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudySmart.Models;
using StudySmart.Services;

namespace StudySmart.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly StudyEngine _studyEngine;

    public ObservableCollection<Subject> Subjects { get; } = new();
    public ObservableCollection<Note> Notes { get; } = new();
    public ObservableCollection<Topic> Topics { get; } = new();
    public ObservableCollection<StudyPlanItem> StudyPlan { get; } = new();
    public ObservableCollection<ReadinessSnapshot> ReadinessSnapshots { get; } = new();

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AddSubjectCommand))]
    private string newSubjectName = string.Empty;

    [ObservableProperty]
    private string newSubjectDescription = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AddSubjectCommand))]
    private DateTimeOffset? newSubjectExamDate = DateTimeOffset.UtcNow.AddDays(30);

    [ObservableProperty]
    private string newNoteContent = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AddTopicCommand))]
    private string newTopicName = string.Empty;

    [ObservableProperty]
    private string newTopicSummary = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AddNoteCommand))]
    [NotifyCanExecuteChangedFor(nameof(GeneratePlanCommand))]
    [NotifyCanExecuteChangedFor(nameof(CaptureReadinessCommand))]
    [NotifyCanExecuteChangedFor(nameof(ExtractTopicsCommand))]
    [NotifyCanExecuteChangedFor(nameof(AddTopicCommand))]
    private Subject? selectedSubject;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(MarkTopicCorrectCommand))]
    [NotifyCanExecuteChangedFor(nameof(MarkTopicIncorrectCommand))]
    private Topic? selectedTopic;

    [ObservableProperty]
    private double readinessScore;

    [ObservableProperty]
    private string statusMessage = "Create a subject and add your first notes to start planning.";

    public MainWindowViewModel()
    {
        _studyEngine = new StudyEngine();
        LoadSubjects();
    }

    private void LoadSubjects()
    {
        Subjects.Clear();
        foreach (var subject in _studyEngine.GetSubjects())
        {
            Subjects.Add(subject);
        }

        if (Subjects.Any())
        {
            SelectedSubject = Subjects.First();
        }
    }

    private void LoadNotesForSelectedSubject()
    {
        Notes.Clear();
        if (SelectedSubject is null)
        {
            return;
        }

        var notes = _studyEngine.GetNotes(SelectedSubject.Id);
        foreach (var note in notes)
        {
            Notes.Add(note);
        }
        ExtractTopicsCommand.NotifyCanExecuteChanged();
    }

    private void LoadTopicsForSelectedSubject()
    {
        Topics.Clear();
        if (SelectedSubject is null)
        {
            return;
        }

        var topics = _studyEngine.GetTopics(SelectedSubject.Id);
        foreach (var topic in topics)
        {
            Topics.Add(topic);
        }

        GeneratePlanCommand.NotifyCanExecuteChanged();
    }

    private void LoadReadinessHistoryForSelectedSubject()
    {
        ReadinessSnapshots.Clear();
        if (SelectedSubject is null)
        {
            return;
        }

        var snapshots = _studyEngine.GetReadinessSnapshots(SelectedSubject.Id);
        foreach (var snapshot in snapshots)
        {
            ReadinessSnapshots.Add(snapshot);
        }
    }

    private bool CanAddSubject() => !string.IsNullOrWhiteSpace(NewSubjectName) && NewSubjectExamDate.HasValue;

    [RelayCommand(CanExecute = nameof(CanAddSubject))]
    private void AddSubject()
    {
        var subject = new Subject
        {
            Name = NewSubjectName.Trim(),
            Description = NewSubjectDescription.Trim(),
            ExamDate = NewSubjectExamDate?.UtcDateTime ?? DateTime.UtcNow,
        };

        _studyEngine.AddSubject(subject);
        LoadSubjects();
        SelectedSubject = Subjects.FirstOrDefault(s => s.Name == subject.Name);
        NewSubjectName = string.Empty;
        NewSubjectDescription = string.Empty;
        NewSubjectExamDate = DateTimeOffset.UtcNow.AddDays(30);
        StatusMessage = "Subject created. Add notes to begin building your study plan.";
    }

    private bool CanAddNote() => SelectedSubject is not null && !string.IsNullOrWhiteSpace(NewNoteContent);

    [RelayCommand(CanExecute = nameof(CanAddNote))]
    private void AddNote()
    {
        if (SelectedSubject is null)
        {
            StatusMessage = "Please select a subject before adding notes.";
            return;
        }

        var note = new Note
        {
            SubjectId = SelectedSubject.Id,
            Content = NewNoteContent.Trim(),
        };

        _studyEngine.AddNote(note);
        LoadNotesForSelectedSubject();
        NewNoteContent = string.Empty;
        StatusMessage = "Note saved. Topic extraction and scheduling can be run next.";
    }

    private bool CanAddTopic() => SelectedSubject is not null && !string.IsNullOrWhiteSpace(NewTopicName);

    [RelayCommand(CanExecute = nameof(CanAddTopic))]
    private void AddTopic()
    {
        if (SelectedSubject is null)
        {
            StatusMessage = "Select a subject before adding a topic.";
            return;
        }

        var topic = new Topic
        {
            SubjectId = SelectedSubject.Id,
            Name = NewTopicName.Trim(),
            Summary = NewTopicSummary.Trim(),
            NextReviewDate = DateTime.UtcNow.AddDays(1),
        };

        _studyEngine.AddTopic(topic);
        LoadTopicsForSelectedSubject();
        NewTopicName = string.Empty;
        NewTopicSummary = string.Empty;
        StatusMessage = "Topic added. Use the review tools to build mastery and schedule your study.";
    }

    private bool CanExtractTopics() => SelectedSubject is not null && Notes.Any();

    [RelayCommand(CanExecute = nameof(CanExtractTopics))]
    private void ExtractTopics()
    {
        if (SelectedSubject is null)
        {
            StatusMessage = "Select a subject before extracting topics.";
            return;
        }

        var extracted = _studyEngine.ExtractTopicsFromNotes(SelectedSubject.Id);
        LoadTopicsForSelectedSubject();
        if (extracted.Count == 0)
        {
            StatusMessage = "No new topics found from notes. Add more notes or create topics manually.";
            return;
        }

        StatusMessage = $"Extracted {extracted.Count} new topic(s) from notes. Review and refine them.";
    }

    private bool CanMarkTopicPractice() => SelectedTopic is not null;

    [RelayCommand(CanExecute = nameof(CanMarkTopicPractice))]
    private void MarkTopicCorrect(Topic topic)
    {
        var updated = _studyEngine.ReviewTopic(topic, true);
        SelectedTopic = updated;
        LoadTopicsForSelectedSubject();
        StatusMessage = $"Good work. '{topic.Name}' is scheduled for review on {updated.NextReviewDate:d}.";
    }

    [RelayCommand(CanExecute = nameof(CanMarkTopicPractice))]
    private void MarkTopicIncorrect(Topic topic)
    {
        var updated = _studyEngine.ReviewTopic(topic, false);
        SelectedTopic = updated;
        LoadTopicsForSelectedSubject();
        StatusMessage = $"Review updated. '{topic.Name}' is back in the next session.";
    }

    private bool CanGeneratePlan() => SelectedSubject is not null;

    [RelayCommand(CanExecute = nameof(CanGeneratePlan))]
    private void GeneratePlan()
    {
        if (SelectedSubject is null)
        {
            StatusMessage = "Select a subject to generate a study plan.";
            return;
        }

        if (!Topics.Any())
        {
            StatusMessage = "Add or extract topics before generating a study plan.";
            return;
        }

        StudyPlan.Clear();
        foreach (var item in _studyEngine.GeneratePlan(SelectedSubject.Id, DateTime.UtcNow))
        {
            StudyPlan.Add(item);
        }

        StatusMessage = "Study plan generated. Review the schedule and start your first session.";
    }

    private bool CanCaptureReadiness() => SelectedSubject is not null;

    [RelayCommand(CanExecute = nameof(CanCaptureReadiness))]
    private void CaptureReadiness()
    {
        if (SelectedSubject is null)
        {
            StatusMessage = "Select a subject to capture readiness.";
            return;
        }

        var snapshot = _studyEngine.CaptureReadiness(SelectedSubject.Id);
        ReadinessScore = snapshot.Score;
        LoadReadinessHistoryForSelectedSubject();
        StatusMessage = $"Readiness snapshot saved: {snapshot.Score:P0}.";
    }

    partial void OnSelectedSubjectChanged(Subject? value)
    {
        LoadNotesForSelectedSubject();
        LoadTopicsForSelectedSubject();
        LoadReadinessHistoryForSelectedSubject();
        StudyPlan.Clear();
        ReadinessScore = 0;
        OnPropertyChanged(nameof(ExamCountdown));
        OnPropertyChanged(nameof(WeakTopicSummary));
        OnPropertyChanged(nameof(LatestReadinessComment));
    }

    public string ExamCountdown
    {
        get
        {
            if (SelectedSubject is null)
            {
                return "No subject selected.";
            }

            var days = (SelectedSubject.ExamDate.Date - DateTime.UtcNow.Date).Days;
            return days >= 0 ? $"{days} days until exam" : "Exam date has passed.";
        }
    }

    public string WeakTopicSummary
    {
        get
        {
            if (!Topics.Any())
            {
                return "No topics yet.";
            }

            var weakCount = Topics.Count(topic => topic.MasteryScore < 0.5);
            return weakCount == 0 ? "No weak topics detected." : $"{weakCount} weak topic(s) need attention.";
        }
    }

    public string LatestReadinessComment => ReadinessSnapshots.LastOrDefault()?.Comment ?? string.Empty;
}
