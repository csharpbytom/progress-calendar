namespace ProgressCalendar.Domain.Entities;
public class ExerciseTemplate
{
    public Guid Id { get; set; }
    public Guid WorkoutDayTemplateId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int? TargetSets { get; set; }
    public int? TargetReps { get; set; }
    public double? TargetWeight { get; set; }
    public string? Notes { get; set; }
}