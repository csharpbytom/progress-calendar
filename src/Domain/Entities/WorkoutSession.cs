namespace ProgressCalendar.Domain.Entities;
public class WorkoutSession
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid? ProgramId { get; set; }
    public DateOnly Date { get; set; }
    public string? Notes { get; set; }
}