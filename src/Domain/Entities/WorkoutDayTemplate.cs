namespace ProgressCalendar.Domain.Entities; 
public class WorkoutDayTemplate
{
    public Guid Id { get; set; }
    public Guid ProgramId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int DayIndex { get; set; } // 0=Monday … 6=Sunday
    public string? Notes { get; set; }
}