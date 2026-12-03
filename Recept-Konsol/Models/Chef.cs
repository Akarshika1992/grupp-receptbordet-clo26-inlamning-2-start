namespace Recept.Models;

/// <summary>
/// En kock, den som har skapat ett recept. Bara förnamn behövs.
/// </summary>
public class Chef
{
    public int Id { get; set; }
    public string FirstName { get; set; } = "";
}
