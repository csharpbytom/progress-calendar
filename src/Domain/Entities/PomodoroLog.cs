namespace ProgressCalendar.Domain.Entities;
public class PomodoroLog
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public DateOnly Date { get; set; }
    public int Minutes { get; set; }
    public string? Tag { get; set; }
}