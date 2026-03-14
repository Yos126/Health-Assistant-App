namespace HS.Models;

public class WeightEntry
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string UserId { get; set; } = "";
    public double WeightKg { get; set; }
    public DateTime RecordedAt { get; set; }
    public string? Note { get; set; }
}
