using Microsoft.EntityFrameworkCore;
using ProgressCalendar.Domain.Entities;

namespace ProgressCalendar.Infrastructure;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<TrainingProgram> Programs => Set<TrainingProgram>();
    public DbSet<WorkoutDayTemplate> DayTemplates => Set<WorkoutDayTemplate>();
    public DbSet<ExerciseTemplate> ExerciseTemplates => Set<ExerciseTemplate>();
    public DbSet<WorkoutSession> Sessions => Set<WorkoutSession>();
    public DbSet<ExerciseLog> ExerciseLogs => Set<ExerciseLog>();
    public DbSet<PomodoroLog> Pomodoros => Set<PomodoroLog>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<User>().HasIndex(x => x.Email).IsUnique();
        b.Entity<WorkoutDayTemplate>().HasIndex(x => new { x.ProgramId, x.DayIndex });
        b.Entity<ExerciseLog>().HasIndex(x => new { x.SessionId, x.ExerciseName });

        base.OnModelCreating(b);
    }
}

