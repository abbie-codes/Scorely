namespace Scorely.Models;

public class Fixture
{
    public int Id { get; set; }
    public int GameWeekId { get; set; }
    public GameWeek GameWeek { get; set; } = null!;
    public string HomeTeam { get; set; } = string.Empty;
    public string AwayTeam { get; set; } = string.Empty;
    public DateTime KickOffTime { get; set; }
    public int? HomeScore { get; set; }
    public int? AwayScore { get; set; }
    public bool IsCompleted { get; set; }
    public string ExternalFixtureId { get; set; } = string.Empty; // For API reference
    public List<Prediction> Predictions { get; set; } = [];
}
