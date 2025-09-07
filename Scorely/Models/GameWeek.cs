namespace Scorely.Models;

public class GameWeek
{
    public int Id { get; set; }
    public int WeekNumber { get; set; }
    public int Season { get; set; } = DateTime.Now.Month >= 8 ? DateTime.Now.Year : DateTime.Now.Year - 1;
    public DateTime DeadlineTime { get; set; }
    public bool IsActive { get; set; }
    public bool IsCompleted { get; set; }
    public List<Fixture> Fixtures { get; set; } = new();
}
