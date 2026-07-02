using CommunityToolkit.Mvvm.ComponentModel;

namespace StudySmart.Models;

public sealed partial class StudyTask : ObservableObject
{
    public int Id { get; set; }

    [ObservableProperty]
    private string title = string.Empty;

    [ObservableProperty]
    private string details = string.Empty;

    [ObservableProperty]
    private int durationMinutes;

    [ObservableProperty]
    private bool isCompleted;
}
