namespace ProgressCalendar.Domain.Entities;
public class ExerciseLog
{
    public Guid Id { get; set; }
    public Guid SessionId { get; set; }
    public string ExerciseName { get; set; } = string.Empty;
    public int SetNumber { get; set; }
    public int Reps { get; set; }
    public double? Weight { get; set; }
    public double? RPE { get; set; }
    public string? Notes { get; set; }
}