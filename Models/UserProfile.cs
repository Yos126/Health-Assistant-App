namespace HS.Models;

public class UserProfile
{
    public string UserId { get; set; } = "";
    public string Nickname { get; set; } = "";
    public double? HeightCm { get; set; }
    public DateOnly? BirthDate { get; set; }
    public string Gender { get; set; } = "";
}
