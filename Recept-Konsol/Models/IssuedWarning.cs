namespace Recept.Models;

/// <summary>
/// Minns vilka varningar som redan visats, så att samma varning inte visas två gånger (önskemål 4).
/// </summary>
public class IssuedWarning
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public int WeekYear { get; set; }
    public int WeekNumber { get; set; }
    public int Percent { get; set; }
}