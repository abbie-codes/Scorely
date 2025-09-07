namespace Scorely.Models;

public class Prediction
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public User User { get; set; } = null!;
    public int FixtureId { get; set; }
    public Fixture Fixture { get; set; } = null!;
    public int PredictedHomeScore { get; set; }
    public int PredictedAwayScore { get; set; }
    public int PointsAwarded { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
