using Microsoft.AspNetCore.Identity;

namespace Scorely.Models;

public class User : IdentityUser
{
    public string DisplayName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public List<LeagueMembership> LeagueMemberships { get; set; } = [];
    public List<Prediction> Predictions { get; set; } = [];
}
